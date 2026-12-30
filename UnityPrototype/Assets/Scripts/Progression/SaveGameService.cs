using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoLifeSimulator.Progression
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int version = 1;
        public int money = 2500;
        public string selectedVehicleId = "starter_sedan";
        public List<string> ownedVehicleIds = new List<string> { "starter_sedan" };
        public List<string> completedMissionIds = new List<string>();
        public float fuelLitres = 45f;
        public float vehicleCondition = 100f;
        public Vector3 playerPosition;
        public float playerYaw;
    }

    /// <summary>Small versioned local save service. Call SaveNow at meaningful checkpoints.</summary>
    public sealed class SaveGameService : MonoBehaviour
    {
        private const string SaveKey = "AutoLifeSimulator.Save.v1";
        public static SaveGameService Instance { get; private set; }
        public PlayerSaveData Data { get; private set; } = new PlayerSaveData();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) { Data = new PlayerSaveData(); return; }
            try
            {
                Data = JsonUtility.FromJson<PlayerSaveData>(json) ?? new PlayerSaveData();
                if (Data.version != 1) Data = new PlayerSaveData();
                if (Data.ownedVehicleIds == null) Data.ownedVehicleIds = new List<string> { "starter_sedan" };
                if (Data.completedMissionIds == null) Data.completedMissionIds = new List<string>();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Save data could not be read; starting with defaults. " + exception.Message);
                Data = new PlayerSaveData();
            }
        }

        public void SaveNow()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public bool OwnsVehicle(string id) => Data.ownedVehicleIds.Contains(id);

        public bool TryPurchaseVehicle(string id, int price)
        {
            if (string.IsNullOrWhiteSpace(id) || OwnsVehicle(id) || price < 0 || Data.money < price) return false;
            Data.money -= price;
            Data.ownedVehicleIds.Add(id);
            SaveNow();
            return true;
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Data.money < amount) return false;
            Data.money -= amount;
            SaveNow();
            return true;
        }

        public void AddMoney(int amount)
        {
            if (amount <= 0) return;
            Data.money = Mathf.Min(int.MaxValue - amount, Data.money) + amount;
            SaveNow();
        }

        public bool CompleteMission(string id, int reward)
        {
            if (string.IsNullOrWhiteSpace(id) || Data.completedMissionIds.Contains(id)) return false;
            Data.completedMissionIds.Add(id);
            AddMoney(Mathf.Max(0, reward));
            SaveNow();
            return true;
        }

        public void StorePlayerPose(Transform player)
        {
            if (player == null) return;
            Data.playerPosition = player.position;
            Data.playerYaw = player.eulerAngles.y;
            SaveNow();
        }

        public void RestorePlayerPose(Transform player)
        {
            if (player == null) return;
            player.SetPositionAndRotation(Data.playerPosition, Quaternion.Euler(0f, Data.playerYaw, 0f));
        }

        private void OnApplicationPause(bool paused) { if (paused) SaveNow(); }
        private void OnApplicationQuit() { SaveNow(); }
    }
}
