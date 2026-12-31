using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Keyboard-only input for the generated editor test rig.
    /// This is for desktop validation; it is not the mobile input implementation.
    /// </summary>
    [RequireComponent(typeof(VehicleDrivetrainController))]
    public sealed class VehicleTestKeyboardInput : MonoBehaviour
    {
        [SerializeField] private VehicleDrivetrainController vehicle;
        [SerializeField, Range(0.1f, 1f)] private float steeringSensitivity = 1f;

        private void Awake()
        {
            if (vehicle == null)
                vehicle = GetComponent<VehicleDrivetrainController>();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (vehicle == null)
                return;

            float throttle = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
            float brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
            float steering = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) steering -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) steering += 1f;

            vehicle.SetDriverInput(throttle, brake, steering * steeringSensitivity,
                Input.GetKey(KeyCode.Space));

            // Hold Left Shift to disengage the clutch; release to engage it.
            vehicle.SetClutch(Input.GetKey(KeyCode.LeftShift) ? 0f : 1f);

            if (Input.GetKeyDown(KeyCode.R)) vehicle.SelectGear(-1);
            if (Input.GetKeyDown(KeyCode.N)) vehicle.SelectGear(0);
            if (Input.GetKeyDown(KeyCode.Alpha1)) vehicle.SelectGear(1);
            if (Input.GetKeyDown(KeyCode.Alpha2)) vehicle.SelectGear(2);
            if (Input.GetKeyDown(KeyCode.Alpha3)) vehicle.SelectGear(3);
            if (Input.GetKeyDown(KeyCode.Alpha4)) vehicle.SelectGear(4);
            if (Input.GetKeyDown(KeyCode.Alpha5)) vehicle.SelectGear(5);
#endif
        }

        private void OnDisable()
        {
            if (vehicle != null)
            {
                vehicle.SetDriverInput(0f, 0f, 0f, false);
                vehicle.SetClutch(1f);
            }
        }
    }
}
