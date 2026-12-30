using System;
using UnityEngine;

namespace AutoLifeSimulator.Domain.Vehicle
{
    /// <summary>
    /// Mutable per-instance condition data. Values are normalized to the range 0..1.
    /// This is domain data, not a visual damage representation.
    /// </summary>
    [Serializable]
    public sealed class VehicleCondition
    {
        [SerializeField, Range(0f, 1f)] private float engineHealth = 1f;
        [SerializeField, Range(0f, 1f)] private float transmissionHealth = 1f;
        [SerializeField, Range(0f, 1f)] private float suspensionHealth = 1f;
        [SerializeField, Range(0f, 1f)] private float brakeHealth = 1f;
        [SerializeField, Range(0f, 1f)] private float tireHealth = 1f;
        [SerializeField, Range(0f, 1f)] private float bodyCondition = 1f;
        [SerializeField, Min(0f)] private float odometerKm;

        public float EngineHealth => engineHealth;
        public float TransmissionHealth => transmissionHealth;
        public float SuspensionHealth => suspensionHealth;
        public float BrakeHealth => brakeHealth;
        public float TireHealth => tireHealth;
        public float BodyCondition => bodyCondition;
        public float OdometerKm => odometerKm;

        public void RecordDistance(float distanceKm)
        {
            if (distanceKm > 0f && !float.IsNaN(distanceKm) && !float.IsInfinity(distanceKm))
                odometerKm += distanceKm;
        }

        public void SetEngineHealth(float value) => engineHealth = Clamp01(value);
        public void SetTransmissionHealth(float value) => transmissionHealth = Clamp01(value);
        public void SetSuspensionHealth(float value) => suspensionHealth = Clamp01(value);
        public void SetBrakeHealth(float value) => brakeHealth = Clamp01(value);
        public void SetTireHealth(float value) => tireHealth = Clamp01(value);
        public void SetBodyCondition(float value) => bodyCondition = Clamp01(value);

        private static float Clamp01(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                return 0f;

            return Mathf.Clamp01(value);
        }
    }
}
