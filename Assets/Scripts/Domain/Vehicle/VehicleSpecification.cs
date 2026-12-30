using System;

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
    /// Static vehicle configuration. This domain model has no UnityEngine dependency.
    /// Persistence and Unity serialization are handled by adapters outside the domain.
    /// </summary>
    [Serializable]
    public sealed class VehicleSpecification
    {
        public string VehicleId { get; }
        public string DisplayName { get; }
        public float MassKg { get; }
        public FuelType Fuel { get; }
        public float EngineDisplacementLitres { get; }
        public float IdleRpm { get; }
        public float RedlineRpm { get; }

        public VehicleSpecification(
            string vehicleId,
            string displayName,
            float massKg,
            FuelType fuel,
            float engineDisplacementLitres,
            float idleRpm,
            float redlineRpm)
        {
            VehicleId = vehicleId;
            DisplayName = displayName;
            MassKg = massKg;
            Fuel = fuel;
            EngineDisplacementLitres = engineDisplacementLitres;
            IdleRpm = idleRpm;
            RedlineRpm = redlineRpm;
        }

        public bool IsValid(out string reason)
        {
            if (string.IsNullOrWhiteSpace(VehicleId))
            {
                reason = "Vehicle ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(DisplayName))
            {
                reason = "Vehicle display name is required.";
                return false;
            }

            if (MassKg <= 0f || float.IsNaN(MassKg) || float.IsInfinity(MassKg))
            {
                reason = "Vehicle mass must be a finite value greater than zero.";
                return false;
            }

            if (IdleRpm < 0f || RedlineRpm <= IdleRpm)
            {
                reason = "RPM limits are invalid.";
                return false;
            }

            if (Fuel != FuelType.Electric &&
                (EngineDisplacementLitres <= 0f ||
                 float.IsNaN(EngineDisplacementLitres) ||
                 float.IsInfinity(EngineDisplacementLitres)))
            {
                reason = "Combustion/hybrid engine displacement must be greater than zero.";
                return false;
            }

            reason = string.Empty;
            return true;
        }
    }
}
