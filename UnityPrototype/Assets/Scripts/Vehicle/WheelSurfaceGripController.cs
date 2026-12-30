using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Applies authored surface grip multipliers to WheelCollider friction
    /// and reports contact/slip telemetry. This is a controllable surface
    /// profile, not a complete tire thermodynamics or Pacejka tire model.
    /// </summary>
    public sealed class WheelSurfaceGripController : MonoBehaviour
    {
        public enum RoadSurface
        {
            DryAsphalt,
            WetAsphalt,
            Gravel,
            Dirt,
            Mud
        }

        [System.Serializable]
        private struct SurfaceGrip
        {
            public RoadSurface surface;
            [Min(0.05f)] public float longitudinalMultiplier;
            [Min(0.05f)] public float lateralMultiplier;
        }

        [SerializeField] private WheelCollider[] wheels;
        [SerializeField] private RoadSurface activeSurface = RoadSurface.DryAsphalt;
        [SerializeField] private SurfaceGrip[] surfaceProfiles =
        {
            new SurfaceGrip { surface = RoadSurface.DryAsphalt, longitudinalMultiplier = 1f, lateralMultiplier = 1f },
            new SurfaceGrip { surface = RoadSurface.WetAsphalt, longitudinalMultiplier = 0.72f, lateralMultiplier = 0.68f },
            new SurfaceGrip { surface = RoadSurface.Gravel, longitudinalMultiplier = 0.62f, lateralMultiplier = 0.58f },
            new SurfaceGrip { surface = RoadSurface.Dirt, longitudinalMultiplier = 0.52f, lateralMultiplier = 0.48f },
            new SurfaceGrip { surface = RoadSurface.Mud, longitudinalMultiplier = 0.32f, lateralMultiplier = 0.28f }
        };

        [Header("Slip telemetry")]
        [SerializeField] private float maximumForwardSlip;
        [SerializeField] private float maximumSidewaysSlip;
        [SerializeField] private int groundedWheelCount;

        private RoadSurface appliedSurface;
        private WheelFrictionCurve[] baseForwardFriction;
        private WheelFrictionCurve[] baseSidewaysFriction;

        public RoadSurface ActiveSurface => activeSurface;
        public float MaximumForwardSlip => maximumForwardSlip;
        public float MaximumSidewaysSlip => maximumSidewaysSlip;
        public int GroundedWheelCount => groundedWheelCount;

        private void Awake()
        {
            CacheBaseFriction();
            appliedSurface = (RoadSurface)(-1);
            ApplySurfaceProfile();
        }

        private void FixedUpdate()
        {
            if (activeSurface != appliedSurface)
                ApplySurfaceProfile();

            maximumForwardSlip = 0f;
            maximumSidewaysSlip = 0f;
            groundedWheelCount = 0;

            if (wheels == null)
                return;

            foreach (WheelCollider wheel in wheels)
            {
                if (wheel == null || !wheel.GetGroundHit(out WheelHit hit))
                    continue;

                groundedWheelCount++;
                maximumForwardSlip = Mathf.Max(maximumForwardSlip, Mathf.Abs(hit.forwardSlip));
                maximumSidewaysSlip = Mathf.Max(maximumSidewaysSlip, Mathf.Abs(hit.sidewaysSlip));
            }
        }

        public void SetSurface(RoadSurface surface)
        {
            if (activeSurface == surface)
                return;

            activeSurface = surface;
            ApplySurfaceProfile();
        }

        private void ApplySurfaceProfile()
        {
            if (wheels == null)
                return;

            SurfaceGrip profile = FindProfile(activeSurface);
            if (baseForwardFriction == null || baseForwardFriction.Length != wheels.Length)
                CacheBaseFriction();

            for (int i = 0; i < wheels.Length; i++)
            {
                WheelCollider wheel = wheels[i];
                if (wheel == null)
                    continue;

                WheelFrictionCurve forward = baseForwardFriction[i];
                forward.stiffness *= profile.longitudinalMultiplier;
                wheel.forwardFriction = forward;

                WheelFrictionCurve sideways = baseSidewaysFriction[i];
                sideways.stiffness *= profile.lateralMultiplier;
                wheel.sidewaysFriction = sideways;
            }

            appliedSurface = activeSurface;
        }


        private void CacheBaseFriction()
        {
            if (wheels == null)
                return;

            baseForwardFriction = new WheelFrictionCurve[wheels.Length];
            baseSidewaysFriction = new WheelFrictionCurve[wheels.Length];

            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] == null)
                    continue;

                baseForwardFriction[i] = wheels[i].forwardFriction;
                baseSidewaysFriction[i] = wheels[i].sidewaysFriction;
            }
        }

        private SurfaceGrip FindProfile(RoadSurface surface)
        {
            if (surfaceProfiles != null)
            {
                foreach (SurfaceGrip profile in surfaceProfiles)
                    if (profile.surface == surface)
                        return profile;
            }

            return new SurfaceGrip
            {
                surface = surface,
                longitudinalMultiplier = 1f,
                lateralMultiplier = 1f
            };
        }
    }
}