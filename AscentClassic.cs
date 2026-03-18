using KRPC.MechJeb.ExtensionMethods;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	/// <summary>
	/// The Classic Ascent Profile.
	/// </summary>
	[KRPCClass(Service = "MechJeb")]
	public class AscentClassic : AscentBase {
		private object turnStartAltitude;
		private object turnStartVelocity;
		private object turnEndAltitude;
		private object turnEndAngle;
		private object turnShapeExponent;

		protected internal override void InitInstance(object instance) {
			base.InitInstance(instance);

			this.turnStartAltitude = AscentSettings.turnStartAltitudeField.GetInstanceValue(instance);
			this.turnStartVelocity = AscentSettings.turnStartVelocityField.GetInstanceValue(instance);
			this.turnEndAltitude = AscentSettings.turnEndAltitudeField.GetInstanceValue(instance);
			this.turnEndAngle = AscentSettings.turnEndAngleField.GetInstanceValue(instance);
			this.turnShapeExponent = AscentSettings.turnShapeExponentField.GetInstanceValue(instance);
		}

		/// <summary>
		/// The turn starts when this altitude is reached.
		/// </summary>
		[KRPCProperty]
		public double TurnStartAltitude {
			get => EditableDouble.Get(this.turnStartAltitude);
			set => EditableDouble.Set(this.turnStartAltitude, value);
		}

		/// <summary>
		/// The turn starts when this velocity is reached.
		/// </summary>
		[KRPCProperty]
		public double TurnStartVelocity {
			get => EditableDouble.Get(this.turnStartVelocity);
			set => EditableDouble.Set(this.turnStartVelocity, value);
		}

		/// <summary>
		/// The turn ends when this altitude is reached.
		/// </summary>
		[KRPCProperty]
		public double TurnEndAltitude {
			get => EditableDouble.Get(this.turnEndAltitude);
			set => EditableDouble.Set(this.turnEndAltitude, value);
		}

		/// <summary>
		/// The final flight path angle.
		/// </summary>
		[KRPCProperty]
		public double TurnEndAngle {
			get => EditableDouble.Get(this.turnEndAngle);
			set => EditableDouble.Set(this.turnEndAngle, value);
		}

		/// <summary>
		/// A value between 0 - 1 describing how steep the turn is.
		/// </summary>
		[KRPCProperty]
		public double TurnShapeExponent {
			get => EditableDouble.Get(this.turnShapeExponent);
			set => EditableDouble.Set(this.turnShapeExponent, value);
		}

		/// <summary>
		/// Whether to enable automatic altitude turn.
		/// </summary>
		[KRPCProperty]
		public bool AutoPath {
			get => (bool)AscentSettings.autoPath.GetValue(this.instance);
			set => AscentSettings.autoPath.SetValue(this.instance, value);
		}

		/// <summary>
		/// A value between 0 and 1.
		/// </summary>
		[KRPCProperty]
		public float AutoTurnPercent {
			get => (float)AscentSettings.autoTurnPerc.GetValue(this.instance);
			set => AscentSettings.autoTurnPerc.SetValue(this.instance, value);
		}

		/// <summary>
		/// A value between 0 and 1.
		/// </summary>
		[KRPCProperty]
		public float AutoTurnSpeedFactor {
			get => (float)AscentSettings.autoTurnSpdFactor.GetValue(this.instance);
			set => AscentSettings.autoTurnSpdFactor.SetValue(this.instance, value);
		}

		[KRPCProperty]
		public double AutoTurnStartAltitude => EditableDouble.Get(AscentSettings.autoTurnStartAltitude, this.instance);

		[KRPCProperty]
		public double AutoTurnStartVelocity => EditableDouble.Get(AscentSettings.autoTurnStartVelocity, this.instance);

		[KRPCProperty]
		public double AutoTurnEndAltitude => EditableDouble.Get(AscentSettings.autoTurnEndAltitude, this.instance);
	}
}
