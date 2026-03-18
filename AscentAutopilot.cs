using System;
using System.Reflection;

using KRPC.MechJeb.ExtensionMethods;
using KRPC.MechJeb.Util;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	internal static class AscentSettings {
		internal const string MechJebType = "MuMech.MechJebModuleAscentSettings";

		internal static FieldInfo ascentPathIdx;
		internal static FieldInfo desiredOrbitAltitudeField;
		internal static FieldInfo desiredInclination;
		internal static FieldInfo autoThrottle;
		internal static FieldInfo correctiveSteering;
		internal static FieldInfo correctiveSteeringGainField;
		internal static FieldInfo forceRoll;
		internal static FieldInfo verticalRollField;
		internal static FieldInfo turnRollField;
		internal static FieldInfo autodeploySolarPanels;
		internal static FieldInfo autoDeployAntennas;
		internal static FieldInfo skipCircularization;
		internal static PropertyInfo autostage;
		internal static FieldInfo limitAoA;
		internal static FieldInfo maxAoAField;
		internal static FieldInfo aoALimitFadeoutPressureField;
		internal static FieldInfo launchPhaseAngleField;
		internal static FieldInfo launchLANDifferenceField;
		internal static FieldInfo warpCountDownField;
		internal static FieldInfo launchingToPlane;
		internal static FieldInfo launchingToRendezvous;
		internal static FieldInfo turnStartAltitudeField;
		internal static FieldInfo turnStartVelocityField;
		internal static FieldInfo turnEndAltitudeField;
		internal static FieldInfo turnEndAngleField;
		internal static FieldInfo turnShapeExponentField;
		internal static FieldInfo autoPath;
		internal static FieldInfo autoTurnPerc;
		internal static FieldInfo autoTurnSpdFactor;
		internal static PropertyInfo autoTurnStartAltitude;
		internal static PropertyInfo autoTurnStartVelocity;
		internal static PropertyInfo autoTurnEndAltitude;

		internal static void InitType(Type type) {
			ascentPathIdx = type.GetCheckedField("AscentTypeInteger");
			desiredOrbitAltitudeField = type.GetCheckedField("DesiredOrbitAltitude");
			desiredInclination = type.GetCheckedField("DesiredInclination");
			autoThrottle = type.GetCheckedField("AutoThrottle");
			correctiveSteering = type.GetCheckedField("CorrectiveSteering");
			correctiveSteeringGainField = type.GetCheckedField("CorrectiveSteeringGain");
			forceRoll = type.GetCheckedField("ForceRoll");
			verticalRollField = type.GetCheckedField("VerticalRoll");
			turnRollField = type.GetCheckedField("TurnRoll");
			autodeploySolarPanels = type.GetCheckedField("AutodeploySolarPanels");
			autoDeployAntennas = type.GetCheckedField("AutoDeployAntennas");
			skipCircularization = type.GetCheckedField("SkipCircularization");
			autostage = type.GetCheckedProperty("Autostage");
			limitAoA = type.GetCheckedField("LimitAoA");
			maxAoAField = type.GetCheckedField("MaxAoA");
			aoALimitFadeoutPressureField = type.GetCheckedField("AoALimitFadeoutPressure");
			launchPhaseAngleField = type.GetCheckedField("LaunchPhaseAngle");
			launchLANDifferenceField = type.GetCheckedField("LaunchLANDifference");
			warpCountDownField = type.GetCheckedField("WarpCountDown");
			launchingToPlane = type.GetCheckedField("LaunchingToPlane");
			launchingToRendezvous = type.GetCheckedField("LaunchingToRendezvous");

			turnStartAltitudeField = type.GetCheckedField("TurnStartAltitude");
			turnStartVelocityField = type.GetCheckedField("TurnStartVelocity");
			turnEndAltitudeField = type.GetCheckedField("TurnEndAltitude");
			turnEndAngleField = type.GetCheckedField("TurnEndAngle");
			turnShapeExponentField = type.GetCheckedField("TurnShapeExponent");
			autoPath = type.GetCheckedField("AutoPath");
			autoTurnPerc = type.GetCheckedField("AutoTurnPerc");
			autoTurnSpdFactor = type.GetCheckedField("AutoTurnSpdFactor", "AutoTurnSpeedFactor");
			autoTurnStartAltitude = type.GetCheckedProperty("AutoTurnStartAltitude");
			autoTurnStartVelocity = type.GetCheckedProperty("AutoTurnStartVelocity");
			autoTurnEndAltitude = type.GetCheckedProperty("AutoTurnEndAltitude");
		}
	}

	/// <summary>
	/// This module controls the Ascent Guidance in MechJeb 2.
	/// </summary>
	/// <remarks>
	/// See <a href="https://github.com/MuMech/MechJeb2/wiki/Ascent-Guidance#initial-pitch-over-issues">MechJeb2 wiki</a> for more guidance on how to optimally set up this autopilot.
	/// </remarks>
	[KRPCClass(Service = "MechJeb")]
	public class AscentAutopilot : KRPCComputerModule {
		internal new const string MechJebType = "MuMech.MechJebModuleAscentBaseAutopilot";

		private const int InternalPSGAscentPathIndex = 1;
		private const int PublicGTAscentPathIndex = 1;
		private const int PublicPSGAscentPathIndex = 2;

		private static FieldInfo status;
		private static FieldInfo timedLaunch;
		private static MethodInfo startCountdown;

		private object settingsInstance;

		private object desiredOrbitAltitude;
		private object correctiveSteeringGain;
		private object verticalRoll;
		private object turnRoll;
		private object maxAoA;
		private object aoALimitFadeoutPressure;
		private object launchPhaseAngle;
		private object launchLANDifference;
		private object warpCountDown;

		internal static new void InitType(Type type) {
			status = type.GetCheckedField("Status", "status");
			timedLaunch = type.GetCheckedField("TimedLaunch", "timedLaunch");
			startCountdown = type.GetCheckedMethod("StartCountdown");
		}

		protected internal override void InitInstance(object instance) {
			base.InitInstance(instance);
			this.settingsInstance = MechJeb.GetComputerModule("AscentSettings");

			this.desiredOrbitAltitude = AscentSettings.desiredOrbitAltitudeField.GetInstanceValue(this.settingsInstance);
			this.correctiveSteeringGain = AscentSettings.correctiveSteeringGainField.GetInstanceValue(this.settingsInstance);
			this.verticalRoll = AscentSettings.verticalRollField.GetInstanceValue(this.settingsInstance);
			this.turnRoll = AscentSettings.turnRollField.GetInstanceValue(this.settingsInstance);
			this.maxAoA = AscentSettings.maxAoAField.GetInstanceValue(this.settingsInstance);
			this.aoALimitFadeoutPressure = AscentSettings.aoALimitFadeoutPressureField.GetInstanceValue(this.settingsInstance);
			this.launchPhaseAngle = AscentSettings.launchPhaseAngleField.GetInstanceValue(this.settingsInstance);
			this.launchLANDifference = AscentSettings.launchLANDifferenceField.GetInstanceValue(this.settingsInstance);
			this.warpCountDown = AscentSettings.warpCountDownField.GetInstanceValue(this.settingsInstance);

			this.AscentPathClassic.InitInstance(this.settingsInstance);
			this.AscentPathGT.InitInstance(null);
			this.AscentPathPVG.InitInstance(MechJeb.GetComputerModule("AscentPSGAutopilot"));

			// Retrieve the current path index set in mechjeb and enable the path representing that index.
			// It fixes the issue with AscentAutopilot reporting empty status due to a disabled path.
			if(instance != null && this.settingsInstance != null)
				this.AscentPathIndex = this.AscentPathIndex;
		}

		public AscentAutopilot() {
			this.AscentPathClassic = new AscentClassic();
			this.AscentPathGT = new AscentGT();
			this.AscentPathPVG = new AscentPVG();
		}

		/// <summary>
		/// The autopilot status; it depends on the selected ascent path.
		/// </summary>
		[KRPCProperty]
		public string Status => status.GetValue(this.instance).ToString();

		/// <summary>
		/// The selected ascent path.
		/// 
		/// 0 = <see cref="AscentClassic" /> (Classic Ascent Profile)
		/// 
		/// 1 = <see cref="AscentGT" /> (legacy GT path, unavailable in MechJeb 2.15.x)
		/// 
		/// 2 = <see cref="AscentPVG" /> (Powered Explicit Guidance (RSS/RO))
		/// </summary>
		[KRPCProperty]
		public int AscentPathIndex {
			get {
				int internalIndex = (int)AscentSettings.ascentPathIdx.GetValue(this.settingsInstance);
				return internalIndex == InternalPSGAscentPathIndex ? PublicPSGAscentPathIndex : internalIndex;
			}
			set {
				if(value < 0 || value > PublicPSGAscentPathIndex)
					return;
				if(value == PublicGTAscentPathIndex)
					throw new InvalidOperationException("The GT ascent path is not available in MechJeb 2.15.x");

				int internalIndex = value == PublicPSGAscentPathIndex ? InternalPSGAscentPathIndex : value;
				AscentSettings.ascentPathIdx.SetValue(this.settingsInstance, internalIndex);
			}
		}

		/// <summary>
		/// Get Classic Ascent Profile settings.
		/// </summary>
		[KRPCProperty]
		public AscentClassic AscentPathClassic { get; }

		/// <summary>
		/// Get legacy Stock-style GravityTurn profile settings.
		/// </summary>
		[KRPCProperty]
		public AscentGT AscentPathGT { get; }

		/// <summary>
		/// Get Powered Explicit Guidance (RSS/RO) profile settings.
		/// </summary>
		[KRPCProperty]
		public AscentPVG AscentPathPVG { get; }

		/// <summary>
		/// The desired altitude in kilometres for the final circular orbit.
		/// </summary>
		[KRPCProperty]
		public double DesiredOrbitAltitude {
			get => EditableDouble.Get(this.desiredOrbitAltitude);
			set => EditableDouble.Set(this.desiredOrbitAltitude, value);
		}

		/// <summary>
		/// The desired inclination in degrees for the final circular orbit.
		/// </summary>
		[KRPCProperty]
		public double DesiredInclination {
			get => EditableDouble.Get(AscentSettings.desiredInclination, this.settingsInstance);
			set => EditableDouble.Set(AscentSettings.desiredInclination, this.settingsInstance, value);
		}

		/// <remarks>Equivalent to <see cref="MechJeb.ThrustController" />.</remarks>
		[KRPCProperty]
		public ThrustController ThrustController => MechJeb.ThrustController;

		/// <summary>
		/// Will cause the craft to steer based on the more accurate velocity vector rather than positional vector (large craft may actually perform better with this box unchecked).
		/// </summary>
		[KRPCProperty]
		public bool CorrectiveSteering {
			get => (bool)AscentSettings.correctiveSteering.GetValue(this.settingsInstance);
			set => AscentSettings.correctiveSteering.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// The gain of corrective steering used by the autopilot.
		/// </summary>
		/// <remarks><see cref="CorrectiveSteering" /> needs to be enabled.</remarks>
		[KRPCProperty]
		public double CorrectiveSteeringGain {
			get => EditableDouble.Get(this.correctiveSteeringGain);
			set => EditableDouble.Set(this.correctiveSteeringGain, value);
		}

		/// <summary>
		/// The state of force roll.
		/// </summary>
		[KRPCProperty]
		public bool ForceRoll {
			get => (bool)AscentSettings.forceRoll.GetValue(this.settingsInstance);
			set => AscentSettings.forceRoll.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// The vertical/climb roll used by the autopilot.
		/// </summary>
		/// <remarks><see cref="ForceRoll" /> needs to be enabled.</remarks>
		[KRPCProperty]
		public double VerticalRoll {
			get => EditableDouble.Get(this.verticalRoll);
			set => EditableDouble.Set(this.verticalRoll, value);
		}

		/// <summary>
		/// The turn roll used by the autopilot.
		/// </summary>
		/// <remarks><see cref="ForceRoll" /> needs to be enabled.</remarks>
		[KRPCProperty]
		public double TurnRoll {
			get => EditableDouble.Get(this.turnRoll);
			set => EditableDouble.Set(this.turnRoll, value);
		}

		/// <summary>
		/// Whether to deploy solar panels automatically when the ascent finishes.
		/// </summary>
		[KRPCProperty]
		public bool AutodeploySolarPanels {
			get => (bool)AscentSettings.autodeploySolarPanels.GetValue(this.settingsInstance);
			set => AscentSettings.autodeploySolarPanels.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// Whether to deploy antennas automatically when the ascent finishes.
		/// </summary>
		[KRPCProperty]
		public bool AutoDeployAntennas {
			get => (bool)AscentSettings.autoDeployAntennas.GetValue(this.settingsInstance);
			set => AscentSettings.autoDeployAntennas.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// Whether to skip circularization burn and do only the ascent.
		/// </summary>
		[KRPCProperty]
		public bool SkipCircularization {
			get => (bool)AscentSettings.skipCircularization.GetValue(this.settingsInstance);
			set => AscentSettings.skipCircularization.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// The autopilot will automatically stage when the current stage has run out of fuel.
		/// Paramethers can be set in <see cref="KRPC.MechJeb.StagingController" />.
		/// </summary>
		[KRPCProperty]
		public bool Autostage {
			get => (bool)AscentSettings.autostage.GetValue(this.settingsInstance, null);
			set => AscentSettings.autostage.SetValue(this.settingsInstance, value, null);
		}

		/// <remarks>Equivalent to <see cref="MechJeb.StagingController" />.</remarks>
		[KRPCProperty]
		public StagingController StagingController => MechJeb.StagingController;

		/// <summary>
		/// Whether to limit angle of attack.
		/// </summary>
		[KRPCProperty]
		public bool LimitAoA {
			get => (bool)AscentSettings.limitAoA.GetValue(this.settingsInstance);
			set => AscentSettings.limitAoA.SetValue(this.settingsInstance, value);
		}

		/// <summary>
		/// The maximal angle of attack used by the autopilot.
		/// </summary>
		/// <remarks><see cref="LimitAoA" /> needs to be enabled</remarks>
		[KRPCProperty]
		public double MaxAoA {
			get => EditableDouble.Get(this.maxAoA);
			set => EditableDouble.Set(this.maxAoA, value);
		}

		/// <summary>
		/// The pressure value when AoA limit is automatically deactivated.
		/// </summary>
		/// <remarks><see cref="LimitAoA" /> needs to be enabled</remarks>
		[KRPCProperty]
		public double AoALimitFadeoutPressure {
			get => EditableDouble.Get(this.aoALimitFadeoutPressure);
			set => EditableDouble.Set(this.aoALimitFadeoutPressure, value);
		}

		[KRPCProperty]
		public double LaunchPhaseAngle {
			get => EditableDouble.Get(this.launchPhaseAngle);
			set => EditableDouble.Set(this.launchPhaseAngle, value);
		}

		[KRPCProperty]
		public double LaunchLANDifference {
			get => EditableDouble.Get(this.launchLANDifference);
			set => EditableDouble.Set(this.launchLANDifference, value);
		}

		[KRPCProperty]
		public int WarpCountDown {
			get => EditableInt.Get(this.warpCountDown);
			set => EditableInt.Set(this.warpCountDown, value);
		}

		/// <summary>
		/// Current autopilot mode. Useful for determining whether the autopilot is performing a timed launch or not.
		/// </summary>
		[KRPCProperty]
		public AscentLaunchMode LaunchMode {
			get {
				if(!(bool)timedLaunch.GetValue(this.instance))
					return AscentLaunchMode.Normal;
				if((bool)AscentSettings.launchingToRendezvous.GetValue(this.settingsInstance))
					return AscentLaunchMode.Rendezvous;
				if((bool)AscentSettings.launchingToPlane.GetValue(this.settingsInstance))
					return AscentLaunchMode.TargetPlane;
				return AscentLaunchMode.Unknown;
			}
		}

		/// <summary>
		/// Abort a known timed launch when it has not started yet
		/// </summary>
		[KRPCMethod]
		public void AbortTimedLaunch() {
			if(this.LaunchMode == AscentLaunchMode.Unknown)
				throw new InvalidOperationException("There is an unknown timed launch ongoing which can't be aborted");

			AscentSettings.launchingToPlane.SetValue(this.settingsInstance, false);
			AscentSettings.launchingToRendezvous.SetValue(this.settingsInstance, false);
			timedLaunch.SetValue(this.instance, false);
		}

		private void StartCountdown(double timeOffset) {
			startCountdown.Invoke(this.instance, new object[] { MechJeb.vesselState.Time + timeOffset });
		}

		/// <summary>
		/// Launch to rendezvous with the selected target.
		/// </summary>
		[KRPCMethod]
		public void LaunchToRendezvous() {
			if(!MechJeb.TargetController.NormalTargetExists)
				throw new InvalidOperationException("Invalid target");
			if(this.AscentPathIndex == PublicPSGAscentPathIndex)
				throw new InvalidOperationException("This action can't be performed in PVG path mode");

			this.AbortTimedLaunch();
			try {
				AscentSettings.launchingToRendezvous.SetValue(this.settingsInstance, true);
				this.StartCountdown(LaunchTiming.TimeToPhaseAngle(this.LaunchPhaseAngle));
			}
			catch(Exception) {
				this.AbortTimedLaunch();
				throw;
			}
		}

		/// <summary>
		/// Launch into the plane of the selected target.
		/// </summary>
		[KRPCMethod]
		public void LaunchToTargetPlane() {
			if(!MechJeb.TargetController.NormalTargetExists)
				throw new InvalidOperationException("Invalid target");

			this.AbortTimedLaunch();
			try {
				Orbit target = MechJeb.TargetController.InternalTargetOrbit;
				AscentSettings.launchingToPlane.SetValue(this.settingsInstance, true);

				Tuple<double, double> item = MathFunctions.MinimumTimeToPlane(target.LAN - this.LaunchLANDifference, target.inclination);
				this.StartCountdown(item.Item1);
				this.DesiredInclination = item.Item2;
			}
			catch(Exception) {
				this.AbortTimedLaunch();
				throw;
			}
		}

		[KRPCEnum(Service = "MechJeb")]
		public enum AscentLaunchMode {
			/// <summary>
			/// The autopilot is not performing a timed launch.
			/// </summary>
			Normal,

			/// <summary>
			/// The autopilot is performing a timed launch to rendezvous with the target vessel.
			/// </summary>
			Rendezvous,

			/// <summary>
			/// The autopilot is performing a timed launch to target plane.
			/// </summary>
			TargetPlane,

			/// <summary>
			/// The autopilot is performing an unknown timed launch.
			/// </summary>
			Unknown = 99
		}
	}

	public abstract class AscentBase : ComputerModule { }
}
