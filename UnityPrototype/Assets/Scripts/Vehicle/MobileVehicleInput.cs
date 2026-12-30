using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Touch-friendly input bridge. Wire the public Down/Up methods to UI
    /// EventTrigger PointerDown/PointerUp events, or call them from custom UI.
    /// </summary>
    public sealed class MobileVehicleInput : MonoBehaviour
    {
        [SerializeField] private VehicleDrivetrainController vehicle;
        [SerializeField, Range(0.1f, 1f)] private float steeringSensitivity = 1f;

        private bool throttleHeld;
        private bool brakeHeld;
        private bool leftHeld;
        private bool rightHeld;
        private bool handbrakeHeld;
        private bool clutchHeld;

        private void Update()
        {
            if (vehicle == null)
                return;

            float throttle = throttleHeld ? 1f : 0f;
            float brake = brakeHeld ? 1f : 0f;
            float steering = ((rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f)) * steeringSensitivity;

            vehicle.SetDriverInput(throttle, brake, steering, handbrakeHeld);
            vehicle.SetClutch(clutchHeld ? 0f : 1f);
        }

        public void ThrottleDown() => throttleHeld = true;
        public void ThrottleUp() => throttleHeld = false;
        public void BrakeDown() => brakeHeld = true;
        public void BrakeUp() => brakeHeld = false;
        public void SteerLeftDown() => leftHeld = true;
        public void SteerLeftUp() => leftHeld = false;
        public void SteerRightDown() => rightHeld = true;
        public void SteerRightUp() => rightHeld = false;
        public void HandbrakeDown() => handbrakeHeld = true;
        public void HandbrakeUp() => handbrakeHeld = false;
        public void ClutchDown() => clutchHeld = true;
        public void ClutchUp() => clutchHeld = false;

        public void SelectReverse() => vehicle?.SelectGear(-1);
        public void SelectNeutral() => vehicle?.SelectGear(0);
        public void SelectFirstGear() => vehicle?.SelectGear(1);
        public void SelectSecondGear() => vehicle?.SelectGear(2);
        public void SelectThirdGear() => vehicle?.SelectGear(3);
        public void SelectFourthGear() => vehicle?.SelectGear(4);
        public void SelectFifthGear() => vehicle?.SelectGear(5);

        private void OnDisable()
        {
            throttleHeld = false;
            brakeHeld = false;
            leftHeld = false;
            rightHeld = false;
            handbrakeHeld = false;
            clutchHeld = false;

            if (vehicle != null)
            {
                vehicle.SetDriverInput(0f, 0f, 0f, false);
                vehicle.SetClutch(1f);
            }
        }
    }
}