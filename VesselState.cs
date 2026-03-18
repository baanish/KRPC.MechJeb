using System;
using System.Reflection;

using KRPC.MechJeb.ExtensionMethods;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	[KRPCClass(Service = "MechJeb")]
	public class VesselState {
		internal const string MechJebType = "MuMech.VesselState";

		// Fields and methods
		private static FieldInfo time;
		private static FieldInfo celestialLongitudeField;
		private static FieldInfo latitudeField;
		private static FieldInfo longitudeField;
		private static FieldInfo massField;
		private static FieldInfo altitudeASLField;
		private static FieldInfo surfaceAltitudeField;
		private static FieldInfo speedSurfaceField;
		private static FieldInfo speedOrbitalField;
		private static FieldInfo dynamicPressureField;
		private static FieldInfo atmosphericDensityField;
		private static FieldInfo aoAField;
		private static FieldInfo sideslipAngleField;

		private static PropertyInfo thrustCurrentProperty;
		private static PropertyInfo thrustAvailableProperty;
		private static FieldInfo thrustCurrentField;
		private static FieldInfo thrustAvailableField;

		private static MethodInfo terminalVelocityMethod;
		private static FieldInfo terminalVelocityField;

		// Instance objects
		private object instance;
		private object celestialLongitude;
		private object latitude;
		private object longitude;
		private object altitudeASL;
		private object speedSurface;
		private object speedOrbital;
		private object aoA;
		private object sideslipAngle;

		internal static void InitType(Type type) {
			time = type.GetCheckedField("time");
			celestialLongitudeField = type.GetCheckedField("celestialLongitude");
			latitudeField = type.GetCheckedField("latitude");
			longitudeField = type.GetCheckedField("longitude");
			massField = type.GetCheckedField("mass");
			altitudeASLField = type.GetCheckedField("altitudeASL");
			surfaceAltitudeField = type.GetCheckedField("surfaceAltitudeASL", "surfaceAltitude");
			speedSurfaceField = type.GetCheckedField("speedSurface");
			speedOrbitalField = type.GetCheckedField("speedOrbital");
			dynamicPressureField = type.GetCheckedField("dynamicPressure");
			atmosphericDensityField = type.GetCheckedField("atmosphericDensity");
			aoAField = type.GetCheckedField("AoA", "angleOfAttack");
			sideslipAngleField = type.GetField("AoS") ?? type.GetField("sideslipAngle");

			thrustCurrentProperty = type.GetProperty("thrustCurrent");
			thrustAvailableProperty = type.GetProperty("thrustAvailable");
			thrustCurrentField = type.GetField("thrustCurrent");
			thrustAvailableField = type.GetField("thrustAvailable");

			terminalVelocityMethod = type.GetMethod("TerminalVelocity");
			terminalVelocityField = type.GetField("terminalVelocity");

			CheckMemberExists(type, sideslipAngleField, "AoS/sideslipAngle");
			CheckMemberExists(type, thrustCurrentProperty ?? (MemberInfo)thrustCurrentField, "thrustCurrent");
			CheckMemberExists(type, thrustAvailableProperty ?? (MemberInfo)thrustAvailableField, "thrustAvailable");
			CheckMemberExists(type, terminalVelocityMethod ?? (MemberInfo)terminalVelocityField, "TerminalVelocity()/terminalVelocity");
		}

		internal void InitInstance(object instance) {
			this.instance = instance;
			this.celestialLongitude = celestialLongitudeField.GetInstanceValue(instance);
			this.latitude = latitudeField.GetInstanceValue(instance);
			this.longitude = longitudeField.GetInstanceValue(instance);
			this.altitudeASL = altitudeASLField.GetInstanceValue(instance);
			this.speedSurface = speedSurfaceField.GetInstanceValue(instance);
			this.speedOrbital = speedOrbitalField.GetInstanceValue(instance);
			this.aoA = aoAField.GetInstanceValue(instance);
			this.sideslipAngle = sideslipAngleField.GetInstanceValue(instance);
		}

		[KRPCProperty]
		public double Time => (double)time.GetInstanceValue(this.instance);

		[KRPCProperty]
		public double CelestialLongitude => MovingAverage.Get(this.celestialLongitude);

		[KRPCProperty]
		public double Latitude => MovingAverage.Get(this.latitude);

		[KRPCProperty]
		public double Longitude => MovingAverage.Get(this.longitude);

		[KRPCProperty]
		public double ThrustCurrent => GetValue(thrustCurrentProperty, thrustCurrentField, this.instance);

		[KRPCProperty]
		public double ThrustAvailable => GetValue(thrustAvailableProperty, thrustAvailableField, this.instance);

		[KRPCProperty]
		public double Mass => (double)massField.GetValue(this.instance);

		[KRPCProperty]
		public double AltitudeASL => MovingAverage.Get(this.altitudeASL);

		[KRPCProperty]
		public double SurfaceAltitude => (double)surfaceAltitudeField.GetValue(this.instance);

		[KRPCProperty]
		public double SpeedSurface => MovingAverage.Get(this.speedSurface);

		[KRPCProperty]
		public double SpeedOrbital => MovingAverage.Get(this.speedOrbital);

		[KRPCProperty]
		public double DynamicPressure => (double)dynamicPressureField.GetValue(this.instance);

		[KRPCProperty]
		public double AtmosphericDensity => (double)atmosphericDensityField.GetValue(this.instance);

		[KRPCProperty]
		public double TerminalVelocity => terminalVelocityMethod != null
			? (double)terminalVelocityMethod.Invoke(this.instance, null)
			: Convert.ToDouble(terminalVelocityField.GetValue(this.instance));

		[KRPCProperty]
		public double AoA => MovingAverage.Get(this.aoA);

		[KRPCProperty]
		public double SideslipAngle => GetMovingAverageValue(this.sideslipAngle, sideslipAngleField);

		private static void CheckMemberExists(Type type, MemberInfo member, string name) {
			if(member == null) {
				string error = type + "." + name + " not found";
				Logger.Severe(error);
				MechJeb.errors.Add(error);
			}
			else
				Logger.Debug(type + "." + name + " found");
		}

		private static double GetValue(PropertyInfo property, FieldInfo field, object instance) {
			if(property != null)
				return Convert.ToDouble(property.GetValue(instance, null));

			return field != null ? Convert.ToDouble(field.GetValue(instance)) : 0d;
		}

		private static double GetMovingAverageValue(object value, FieldInfo field) {
			if(value == null || field == null)
				return 0d;

			return field.FieldType.FullName == MovingAverage.MechJebType
				? MovingAverage.Get(value)
				: Convert.ToDouble(value);
		}
	}
}
