using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>Copies WheelCollider world pose to the corresponding wheel mesh.</summary>
    public sealed class WheelVisualSynchronizer : MonoBehaviour
    {
        [System.Serializable]
        private struct WheelBinding
        {
            public WheelCollider collider;
            public Transform visual;
        }

        [SerializeField] private WheelBinding[] wheels;

        private void LateUpdate()
        {
            if (wheels == null)
                return;

            foreach (WheelBinding wheel in wheels)
            {
                if (wheel.collider == null || wheel.visual == null)
                    continue;

                wheel.collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheel.visual.SetPositionAndRotation(position, rotation);
            }
        }
    }
}