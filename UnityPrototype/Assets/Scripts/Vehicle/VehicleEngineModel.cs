using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Lumped-parameter combustion engine model.
    /// Uses crankshaft inertia, a normalized torque curve, friction loss,
    /// idle control, and a bounded clutch torque estimate.
    /// Values require calibration; this is not an engine-specific validated model.
    /// </summary>
    public sealed class VehicleEngineModel : MonoBehaviour
    {
        [Header("Engine parameters")]
        [SerializeField, Min(100f)] private float idleRpm = 850f;
        [SerializeField, Min(1000f)] private float redlineRpm = 6500f;
        [SerializeField, Min(1f)] private float peakTorqueNm = 220f;
        [SerializeField, Min(0.01f)] private float rotationalInertia = 0.22f;
        [SerializeField, Min(0f)] private float frictionTorqueNm = 18f;
        [SerializeField, Min(0f)] private float clutchCapacityNm = 320f;
        [SerializeField, Min(0f)] private float clutchSlipGain = 8f;
        [SerializeField, Min(0f)] private float idleControlTorqueNm = 45f;

        [Header("Normalized torque curve")]
        [SerializeField] private AnimationCurve torqueCurve = new AnimationCurve(
            new Keyframe(0f, 0.65f),
            new Keyframe(0.35f, 1f),
            new Keyframe(0.7f, 0.92f),
            new Keyframe(1f, 0.65f));

        [Header("Runtime telemetry")]
        [SerializeField] private float rpm = 850f;
        [SerializeField] private float combustionTorqueNm;
        [SerializeField] private float clutchTorqueNm;
        [SerializeField] private float frictionLossNm;

        private float angularVelocity;

        public float Rpm => rpm;
        public float CombustionTorqueNm => combustionTorqueNm;
        public float ClutchTorqueNm => clutchTorqueNm;
        public float FrictionLossNm => frictionLossNm;

        private void Awake()
        {
            rpm = Mathf.Max(idleRpm, rpm);
            angularVelocity = RpmToRadians(rpm);
        }

        /// <summary>
        /// Advances the engine by one physics step.
        /// wheelCoupledRpm is the absolute engine-side speed implied by driven wheels.
        /// clutchEngagement is 0..1; gearInNeutral disables clutch torque transfer.
        /// Returns torque delivered through the clutch at the engine shaft.
        /// </summary>
        public float Step(float throttle, float clutchEngagement, float wheelCoupledRpm, bool gearInNeutral, float deltaTime)
        {
            float dt = Mathf.Max(0.0001f, deltaTime);
            float normalizedRpm = Mathf.InverseLerp(idleRpm, redlineRpm, rpm);
            combustionTorqueNm = peakTorqueNm * Mathf.Max(0f, torqueCurve.Evaluate(normalizedRpm)) * Mathf.Clamp01(throttle);

            frictionLossNm = frictionTorqueNm + angularVelocity * 0.015f;
            float idleAssist = rpm < idleRpm + 250f ? idleControlTorqueNm * (1f - Mathf.Clamp01(throttle)) : 0f;

            float coupledOmega = RpmToRadians(Mathf.Max(0f, wheelCoupledRpm));
            float slip = angularVelocity - coupledOmega;
            float capacity = gearInNeutral ? 0f : clutchCapacityNm * Mathf.Clamp01(clutchEngagement);
            clutchTorqueNm = Mathf.Clamp(slip * clutchSlipGain, -capacity, capacity);

            float netTorque = combustionTorqueNm + idleAssist - frictionLossNm - clutchTorqueNm;
            angularVelocity += (netTorque / Mathf.Max(0.01f, rotationalInertia)) * dt;

            float minimumOmega = RpmToRadians(idleRpm * 0.55f);
            float maximumOmega = RpmToRadians(redlineRpm);
            angularVelocity = Mathf.Clamp(angularVelocity, minimumOmega, maximumOmega);
            rpm = RadiansToRpm(angularVelocity);

            return clutchTorqueNm;
        }

        public void ResetEngine(float startRpm = -1f)
        {
            rpm = startRpm > 0f ? Mathf.Clamp(startRpm, idleRpm * 0.55f, redlineRpm) : idleRpm;
            angularVelocity = RpmToRadians(rpm);
            combustionTorqueNm = 0f;
            clutchTorqueNm = 0f;
        }

        private static float RpmToRadians(float value) => value * (2f * Mathf.PI / 60f);
        private static float RadiansToRpm(float value) => value * (60f / (2f * Mathf.PI));
    }
}