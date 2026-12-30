using System;

namespace AutoLifeSimulator.Domain.Vehicle
{
    /// <summary>
    /// Mutable per-instance condition data. Values are normalized to the range 0..1.
    /// This is domain data, not a visual damage representation, and has no Unity dependency.
    /// </summary>
    [Serializable]
    public sealed class VehicleCondition
    {
        public float EngineHealth { get; private set; } = 1f;
        public float TransmissionHealth { get; private set; } = 1f;
        public float SuspensionHealth { get; private set; } = 1f;
        public float BrakeHealth { get; private set; } = 1f;
        public float TireHealth { get; private set; } = 1f;
        public float BodyCondition { get; private set; } = 1f;
        public float OdometerKm { get; private set; }

        public void RecordDistance(float distanceKm)
        {
            if (distanceKm > 0f && IsFinite(distanceKm))
                OdometerKm += distanceKm;
        }

        public void SetEngineHealth(float value) => EngineHealth = Clamp01(value);
        public void SetTransmissionHealth(float value) => TransmissionHealth = Clamp01(value);
        public void SetSuspensionHealth(float value) => SuspensionHealth = Clamp01(value);
        public void SetBrakeHealth(float value) => BrakeHealth = Clamp01(value);
        public void SetTireHealth(float value) => TireHealth = Clamp01(value);
        public void SetBodyCondition(float value) => BodyCondition = Clamp01(value);

        private static float Clamp01(float value)
        {
            if (!IsFinite(value))
                return 0f;

            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static bool IsFinite(float value) =>
            !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
