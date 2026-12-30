using System.Collections.Generic;
using UnityEngine;

namespace AutoLifeSimulator.World
{
    /// <summary>
    /// Distance-based chunk loader for a large modular world. Chunks are selected
    /// deterministically from the assigned prefab set and unloaded outside the radius.
    /// Keep chunk prefabs lightweight and use baked lighting/LODs for mobile.
    /// </summary>
    public sealed class WorldChunkStreamer : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private GameObject[] chunkPrefabs;
        [SerializeField, Min(20f)] private float chunkSize = 100f;
        [SerializeField, Range(1, 5)] private int loadRadius = 2;
        [SerializeField, Min(1)] private int maxChunksPerUpdate = 2;

        private readonly Dictionary<Vector2Int, GameObject> loaded = new Dictionary<Vector2Int, GameObject>();
        private readonly List<Vector2Int> removeBuffer = new List<Vector2Int>();
        private Vector2Int lastCenter = new Vector2Int(int.MinValue, int.MinValue);

        private void Update()
        {
            if (target == null || chunkPrefabs == null || chunkPrefabs.Length == 0) return;
            Vector2Int center = new Vector2Int(
                Mathf.FloorToInt(target.position.x / chunkSize),
                Mathf.FloorToInt(target.position.z / chunkSize));
            if (center != lastCenter)
            {
                lastCenter = center;
                UnloadDistant(center);
            }
            int spawned = 0;
            for (int ring = 0; ring <= loadRadius && spawned < maxChunksPerUpdate; ring++)
            {
                for (int x = -ring; x <= ring && spawned < maxChunksPerUpdate; x++)
                for (int z = -ring; z <= ring && spawned < maxChunksPerUpdate; z++)
                {
                    if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) != ring) continue;
                    Vector2Int key = center + new Vector2Int(x, z);
                    if (loaded.ContainsKey(key)) continue;
                    SpawnChunk(key);
                    spawned++;
                }
            }
        }

        private void SpawnChunk(Vector2Int key)
        {
            int hash = Mathf.Abs((key.x * 73856093) ^ (key.y * 19349663));
            GameObject prefab = chunkPrefabs[hash % chunkPrefabs.Length];
            Vector3 position = new Vector3(key.x * chunkSize, 0f, key.y * chunkSize);
            loaded[key] = Instantiate(prefab, position, Quaternion.identity, transform);
        }

        private void UnloadDistant(Vector2Int center)
        {
            removeBuffer.Clear();
            foreach (KeyValuePair<Vector2Int, GameObject> pair in loaded)
                if (Mathf.Max(Mathf.Abs(pair.Key.x - center.x), Mathf.Abs(pair.Key.y - center.y)) > loadRadius + 1)
                    removeBuffer.Add(pair.Key);
            foreach (Vector2Int key in removeBuffer)
            {
                if (loaded[key] != null) Destroy(loaded[key]);
                loaded.Remove(key);
            }
        }

        private void OnDestroy()
        {
            foreach (GameObject chunk in loaded.Values)
                if (chunk != null) Destroy(chunk);
            loaded.Clear();
        }
    }
}
