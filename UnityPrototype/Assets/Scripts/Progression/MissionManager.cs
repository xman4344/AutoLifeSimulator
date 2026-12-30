using System;
using UnityEngine;
using AutoLifeSimulator.Progression;

namespace AutoLifeSimulator.Missions
{
    [Serializable]
    public sealed class MissionDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        [Min(0)] public int reward = 250;
    }

    /// <summary>Simple one-shot mission completion and reward manager.</summary>
    public sealed class MissionManager : MonoBehaviour
    {
        [SerializeField] private MissionDefinition[] missions;
        public event Action<MissionDefinition> MissionCompleted;

        public bool TryComplete(string missionId)
        {
            MissionDefinition mission = Find(missionId);
            if (mission == null || SaveGameService.Instance == null) return false;
            if (!SaveGameService.Instance.CompleteMission(mission.id, mission.reward)) return false;
            MissionCompleted?.Invoke(mission);
            return true;
        }

        public bool IsCompleted(string missionId)
        {
            return SaveGameService.Instance != null &&
                   SaveGameService.Instance.Data.completedMissionIds.Contains(missionId);
        }

        private MissionDefinition Find(string id)
        {
            if (missions == null) return null;
            foreach (MissionDefinition mission in missions)
                if (mission != null && mission.id == id) return mission;
            return null;
        }
    }

    [RequireComponent(typeof(Collider))]
    public sealed class MissionTrigger : MonoBehaviour
    {
        [SerializeField] private MissionManager manager;
        [SerializeField] private string missionId;
        [SerializeField] private string playerTag = "Player";
        private bool completed;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (completed || !other.CompareTag(playerTag) || manager == null) return;
            completed = manager.TryComplete(missionId);
        }
    }
}
