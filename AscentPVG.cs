using System;
using System.Reflection;

using KRPC.MechJeb.ExtensionMethods;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	internal static class AscentPSG {
		internal const string MechJebType = "MuMech.MechJebModuleAscentPSGAutopilot";

		internal static FieldInfo pitchStartVelocityField;
		internal static FieldInfo pitchRateField;
		internal static FieldInfo desiredApoapsisField;
		internal static FieldInfo attachAltFlag;
		internal static FieldInfo desiredAttachAltField;
		internal static FieldInfo dynamicPressureTriggerField;
		internal static FieldInfo stagingTriggerField;
		internal static FieldInfo stagingTriggerFlag;
		internal static FieldInfo fixedCoast;
		internal static FieldInfo fixedCoastLengthField;

		internal static void InitType(Type type) {
			pitchStartVelocityField = type.GetCheckedField("PitchStartVelocity");
			pitchRateField = type.GetCheckedField("PitchRate");
			desiredApoapsisField = type.GetCheckedField("DesiredApoapsis");
			attachAltFlag = type.GetCheckedField("AttachAltFlag");
			desiredAttachAltField = type.GetCheckedField("DesiredAttachAlt");
			dynamicPressureTriggerField = type.GetCheckedField("DynamicPressureTrigger");
			stagingTriggerField = type.GetCheckedField("StagingTrigger");
			stagingTriggerFlag = type.GetCheckedField("StagingTriggerFlag");
			fixedCoast = type.GetCheckedField("FixedCoast");
			fixedCoastLengthField = type.GetCheckedField("FixedCoastLength");
		}
	}

	/// <summary>
	/// The Primer Vector Guidance (RSS/RO) profile.
	/// </summary>
	[KRPCClass(Service = "MechJeb")]
	public class AscentPVG : AscentBase {
		private object pitchStartVelocity;
		private object pitchRate;
		private object desiredApoapsis;
		private object desiredAttachAlt;
		private object dynamicPressureTrigger;
		private object stagingTrigger;
		private object fixedCoastLength;

		protected internal override void InitInstance(object instance) {
			base.InitInstance(instance);

			this.pitchStartVelocity = AscentPSG.pitchStartVelocityField.GetInstanceValue(instance);
			this.pitchRate = AscentPSG.pitchRateField.GetInstanceValue(instance);
			this.desiredApoapsis = AscentPSG.desiredApoapsisField.GetInstanceValue(instance);
			this.desiredAttachAlt = AscentPSG.desiredAttachAltField.GetInstanceValue(instance);
			this.dynamicPressureTrigger = AscentPSG.dynamicPressureTriggerField.GetInstanceValue(instance);
			this.stagingTrigger = AscentPSG.stagingTriggerField.GetInstanceValue(instance);
			this.fixedCoastLength = AscentPSG.fixedCoastLengthField.GetInstanceValue(instance);
		}

		[KRPCProperty]
		public double PitchStartVelocity {
			get => EditableDouble.Get(this.pitchStartVelocity);
			set => EditableDouble.Set(this.pitchStartVelocity, value);
		}

		[KRPCProperty]
		public double PitchRate {
			get => EditableDouble.Get(this.pitchRate);
			set => EditableDouble.Set(this.pitchRate, value);
		}

		/// <summary>
		/// The target apoapsis in meters.
		/// </summary>
		[KRPCProperty]
		public double DesiredApoapsis {
			get => EditableDouble.Get(this.desiredApoapsis);
			set => EditableDouble.Set(this.desiredApoapsis, value);
		}

		[KRPCProperty]
		public bool AttachAltFlag {
			get => (bool)AscentPSG.attachAltFlag.GetValue(this.instance);
			set => AscentPSG.attachAltFlag.SetValue(this.instance, value);
		}

		[KRPCProperty]
		public double DesiredAttachAlt {
			get => EditableDouble.Get(this.desiredAttachAlt);
			set => EditableDouble.Set(this.desiredAttachAlt, value);
		}

		[KRPCProperty]
		public double DynamicPressureTrigger {
			get => EditableDouble.Get(this.dynamicPressureTrigger);
			set => EditableDouble.Set(this.dynamicPressureTrigger, value);
		}

		[KRPCProperty]
		public int StagingTrigger {
			get => EditableInt.Get(this.stagingTrigger);
			set => EditableInt.Set(this.stagingTrigger, value);
		}

		[KRPCProperty]
		public bool StagingTriggerFlag {
			get => (bool)AscentPSG.stagingTriggerFlag.GetValue(this.instance);
			set => AscentPSG.stagingTriggerFlag.SetValue(this.instance, value);
		}

		[KRPCProperty]
		public bool FixedCoast {
			get => (bool)AscentPSG.fixedCoast.GetValue(this.instance);
			set => AscentPSG.fixedCoast.SetValue(this.instance, value);
		}

		[KRPCProperty]
		public double FixedCoastLength {
			get => EditableDouble.Get(this.fixedCoastLength);
			set => EditableDouble.Set(this.fixedCoastLength, value);
		}
	}
}
