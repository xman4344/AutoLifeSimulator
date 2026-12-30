using System;
using UnityEngine;

namespace AutoLifeSimulator.Domain.Vehicle
{
    public enum FuelType
    {
        Petrol,
        Diesel,
        Electric,
        Hybrid,
        Other
    }

    /// <summary>
    /// Static vehicle configuration. Keep this model free of scene/runtime object references.
    /// </summary>
    [Serializable]
    public sealed class VehicleSpecification
    {
        [SerializeField] private string vehicleId;
        [SerializeField] private string displayName;
        [SerializeField] private float massKg;
        [SerializeField] private FuelType fuelType;
        [SerializeField] private float engineDisplacementLitres;
        [SerializeField] private float idleRpm;
        [SerializeField] private float redlineRpm;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public float MassKg => massKg;
        public FuelType Fuel => fuelType;
        public float EngineDisplacementLitres => engineDisplacementLitres;
        public float IdleRpm => idleRpm;
        public float RedlineRpm => redlineRpm;

        public bool IsValid(out string reason)
        {
            if (string.IsNullOrWhiteSpace(vehicleId))
            {
                reason = "Vehicle ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                reason = "Vehicle display name is required.";
                return false;
            }

            if (massKg <= 0f)
            {
                reason = "Vehicle mass must be greater than zero.";
                return false;
            }

            if (idleRpm < 0f || redlineRpm <= idleRpm)
            {
                reason = "RPM limits are invalid.";
                return false;
            }

            if (fuelType != FuelType.Electric && engineDisplacementLitres <= 0f)
            {
                reason = "Combustion/hybrid engine displacement must be greater than zero.";
                return false;
            }

            reason = string.Empty;
            return true;
        }
    }
}
