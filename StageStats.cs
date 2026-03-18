using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

using KRPC.MechJeb.ExtensionMethods;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	/// <summary>
	/// Per-stage performance estimates from MechJeb.
	/// </summary>
	[KRPCClass(Service = "MechJeb")]
	public class StageStats : ComputerModule {
		internal new const string MechJebType = "MuMech.MechJebModuleStageStats";

		private static MethodInfo requestUpdate;
		private static FieldInfo atmoStatsField;
		private static FieldInfo vacStatsField;

		internal static new void InitType(Type type) {
			requestUpdate = type.GetCheckedMethod("RequestUpdate");
			atmoStatsField = type.GetCheckedField("AtmoStats", "atmoStats");
			vacStatsField = type.GetCheckedField("VacStats", "vacStats");
		}

		/// <summary>
		/// Refresh the underlying stage simulation results.
		/// </summary>
		[KRPCMethod]
		public void Update() {
			if(requestUpdate == null)
				return;

			ParameterInfo[] parameters = requestUpdate.GetParameters();
			if(parameters.Length == 0)
				requestUpdate.Invoke(this.instance, null);
			else if(parameters.Length == 1)
				requestUpdate.Invoke(this.instance, new object[] { this });
			else if(parameters.Length == 2)
				requestUpdate.Invoke(this.instance, new object[] { this, false });
			else
				requestUpdate.Invoke(this.instance, new object[parameters.Length]);
		}

		/// <summary>
		/// Per-stage atmospheric performance estimates.
		/// </summary>
		[KRPCProperty]
		public List<StageInfo> AtmosphericStats => this.GetStats(atmoStatsField);

		/// <summary>
		/// Per-stage vacuum performance estimates.
		/// </summary>
		[KRPCProperty]
		public List<StageInfo> VacuumStats => this.GetStats(vacStatsField);

		private List<StageInfo> GetStats(FieldInfo statsField) {
			this.Update();
			return StageInfo.CreateList(statsField.GetInstanceValue(this.instance));
		}
	}

	/// <summary>
	/// A single stage performance estimate.
	/// </summary>
	[KRPCClass(Service = "MechJeb")]
	public class StageInfo {
		private static bool typeInitialized;

		private static FieldInfo deltaTimeField;
		private static FieldInfo deltaVField;
		private static FieldInfo endMassField;
		private static FieldInfo ispField;
		private static FieldInfo startMassField;

		private static MethodInfo startTWRMethod;
		private static MethodInfo maxTWRMethod;
		private static FieldInfo startTWRField;
		private static FieldInfo maxTWRField;

		private object instance;
		private double geeASL;

		internal static void InitType(Type type) {
			deltaTimeField = type.GetCheckedField("DeltaTime", "deltaTime");
			deltaVField = type.GetCheckedField("DeltaV", "deltaV");
			endMassField = type.GetCheckedField("EndMass", "endMass");
			ispField = type.GetCheckedField("Isp", "isp");
			startMassField = type.GetCheckedField("StartMass", "startMass");

			startTWRMethod = type.GetMethod("StartTWR", new Type[] { typeof(double) });
			maxTWRMethod = type.GetMethod("MaxTWR", new Type[] { typeof(double) });
			startTWRField = type.GetField("startTWR") ?? type.GetField("StartTWR");
			maxTWRField = type.GetField("maxTWR") ?? type.GetField("MaxTWR");

			CheckMemberExists(type, startTWRMethod ?? (MemberInfo)startTWRField, "StartTWR()/startTWR");
			CheckMemberExists(type, maxTWRMethod ?? (MemberInfo)maxTWRField, "MaxTWR()/maxTWR");

			typeInitialized = true;
		}

		internal void InitInstance(object instance, double geeASL) {
			EnsureTypeInitialized(instance);
			this.instance = instance;
			this.geeASL = geeASL;
		}

		internal static List<StageInfo> CreateList(object statsCollection) {
			List<StageInfo> result = new List<StageInfo>();
			if(statsCollection == null)
				return result;

			IEnumerable enumerable = statsCollection as IEnumerable;
			if(enumerable == null)
				return result;

			double geeASL = FlightGlobals.ActiveVessel != null && FlightGlobals.ActiveVessel.mainBody != null
				? FlightGlobals.ActiveVessel.mainBody.GeeASL
				: 1d;

			foreach(object item in enumerable) {
				if(item == null)
					continue;

				StageInfo stageInfo = new StageInfo();
				stageInfo.InitInstance(item, geeASL);
				result.Add(stageInfo);
			}

			return result;
		}

		[KRPCProperty]
		public double DeltaV => (double)deltaVField.GetValue(this.instance);

		[KRPCProperty]
		public double StartMass => (double)startMassField.GetValue(this.instance);

		[KRPCProperty]
		public double EndMass => (double)endMassField.GetValue(this.instance);

		[KRPCProperty]
		public double Isp => (double)ispField.GetValue(this.instance);

		[KRPCProperty]
		public double BurnTime => (double)deltaTimeField.GetValue(this.instance);

		[KRPCProperty]
		public double StartTWR => this.GetTWR(startTWRMethod, startTWRField);

		[KRPCProperty]
		public double MaxTWR => this.GetTWR(maxTWRMethod, maxTWRField);

		private static void EnsureTypeInitialized(object instance) {
			if(typeInitialized || instance == null)
				return;

			InitType(instance.GetType());
		}

		private static void CheckMemberExists(Type type, MemberInfo member, string name) {
			if(member == null) {
				string error = type + "." + name + " not found";
				Logger.Severe(error);
				MechJeb.errors.Add(error);
			}
			else
				Logger.Debug(type + "." + name + " found");
		}

		private double GetTWR(MethodInfo method, FieldInfo field) {
			if(method != null)
				return (double)method.Invoke(this.instance, new object[] { this.geeASL });

			if(field != null)
				return Convert.ToDouble(field.GetValue(this.instance));

			return 0d;
		}
	}
}
