using System;
using UnityEngine;
using AutoLifeSimulator.Progression;

namespace AutoLifeSimulator.Garage
{
    [Serializable]
    public sealed class GarageVehicleEntry
    {
        public string id;
        public string displayName;
        [Min(0)] public int price;
        public GameObject prefab;
    }

    /// <summary>Runtime garage catalog, ownership, purchase and vehicle selection.</summary>
    public sealed class GarageManager : MonoBehaviour
    {
        [SerializeField] private GarageVehicleEntry[] catalog;
        [SerializeField] private Transform vehicleSpawnPoint;
        private GameObject activeVehicle;

        public GameObject ActiveVehicle => activeVehicle;

        public bool Purchase(string vehicleId)
        {
            GarageVehicleEntry entry = Find(vehicleId);
            return entry != null && SaveGameService.Instance != null &&
                   SaveGameService.Instance.TryPurchaseVehicle(entry.id, entry.price);
        }

        public bool SelectOwnedVehicle(string vehicleId)
        {
            GarageVehicleEntry entry = Find(vehicleId);
            if (entry == null || entry.prefab == null || SaveGameService.Instance == null ||
                !SaveGameService.Instance.OwnsVehicle(vehicleId)) return false;

            if (activeVehicle != null) Destroy(activeVehicle);
            Transform spawn = vehicleSpawnPoint != null ? vehicleSpawnPoint : transform;
            activeVehicle = Instantiate(entry.prefab, spawn.position, spawn.rotation);
            SaveGameService.Instance.Data.selectedVehicleId = vehicleId;
            SaveGameService.Instance.SaveNow();
            return true;
        }

        public bool RepairActiveVehicle()
        {
            VehicleCondition condition = activeVehicle != null ? activeVehicle.GetComponent<VehicleCondition>() : null;
            return condition != null && condition.TryRepair();
        }

        private GarageVehicleEntry Find(string id)
        {
            if (catalog == null) return null;
            foreach (GarageVehicleEntry entry in catalog)
                if (entry != null && string.Equals(entry.id, id, StringComparison.Ordinal)) return entry;
            return null;
        }
    }
}
