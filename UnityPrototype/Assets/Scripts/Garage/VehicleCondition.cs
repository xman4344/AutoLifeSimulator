using UnityEngine;
using AutoLifeSimulator.Progression;

namespace AutoLifeSimulator.Garage
{
    /// <summary>Prototype wear, fuel and repair economy for a vehicle.</summary>
    public sealed class VehicleCondition : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float conditionPercent = 100f;
        [SerializeField, Min(0f)] private float fuelLitres = 45f;
        [SerializeField, Min(1f)] private float repairCostPerConditionPoint = 12f;
        [SerializeField, Min(0f)] private float tankCapacityLitres = 55f;

        public float ConditionPercent => conditionPercent;
        public float FuelLitres => fuelLitres;
        public bool NeedsRepair => conditionPercent < 99.9f;

        public void ApplyWear(float amount)
        {
            if (amount <= 0f) return;
            conditionPercent = Mathf.Clamp(conditionPercent - amount, 0f, 100f);
        }

        public bool TryConsumeFuel(float litres)
        {
            if (litres <= 0f || fuelLitres < litres) return false;
            fuelLitres -= litres;
            return true;
        }

        public bool TryRefuel(float litres, int costPerLitre)
        {
            if (litres <= 0f || costPerLitre < 0 || SaveGameService.Instance == null) return false;
            float accepted = Mathf.Min(litres, tankCapacityLitres - fuelLitres);
            int cost = Mathf.CeilToInt(accepted * costPerLitre);
            if (accepted <= 0f || !SaveGameService.Instance.TrySpend(cost)) return false;
            fuelLitres += accepted;
            return true;
        }

        public bool TryRepair()
        {
            if (!NeedsRepair || SaveGameService.Instance == null) return false;
            int cost = Mathf.CeilToInt((100f - conditionPercent) * repairCostPerConditionPoint);
            if (!SaveGameService.Instance.TrySpend(cost)) return false;
            conditionPercent = 100f;
            return true;
        }

        public void Restore(float condition, float fuel)
        {
            conditionPercent = Mathf.Clamp(condition, 0f, 100f);
            fuelLitres = Mathf.Clamp(fuel, 0f, tankCapacityLitres);
        }
    }
}
