using System;

using KRPC.Service.Attributes;

namespace KRPC.MechJeb {
	/// <summary>
	/// Legacy Stock-style GravityTurn profile settings.
	/// </summary>
	/// <remarks>
	/// MechJeb 2.15.x removed the GT ascent path entirely, so these members are preserved only to keep the kRPC API surface stable.
	/// </remarks>
	[KRPCClass(Service = "MechJeb")]
	public class AscentGT : AscentBase {
		private static InvalidOperationException Unsupported() {
			return new InvalidOperationException("The GT ascent path was removed in MechJeb 2.15.x");
		}

		protected internal override void InitInstance(object instance) {
			base.InitInstance(instance);
		}

		[KRPCProperty]
		public double TurnStartAltitude {
			get => throw Unsupported();
			set => throw Unsupported();
		}

		[KRPCProperty]
		public double TurnStartVelocity {
			get => throw Unsupported();
			set => throw Unsupported();
		}

		[KRPCProperty]
		public double TurnStartPitch {
			get => throw Unsupported();
			set => throw Unsupported();
		}

		[KRPCProperty]
		public double IntermediateAltitude {
			get => throw Unsupported();
			set => throw Unsupported();
		}

		[KRPCProperty]
		public double HoldAPTime {
			get => throw Unsupported();
			set => throw Unsupported();
		}
	}
}
