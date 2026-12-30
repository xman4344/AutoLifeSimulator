using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Prototype ABS/TCS assist using WheelCollider slip telemetry.
    /// This is a simple global-per-axle intervention, not a production ABS
    /// hydraulic modulator or a fully calibrated traction-control system.
    /// </summary>
    [RequireComponent(typeof(VehicleDrivetrainController))]
    public sealed class VehicleStabilityAssist : MonoBehaviour
    {
        [Header("Feature switches")]
        [SerializeField] private bool absEnabled = true;
        [SerializeField] private bool tractionControlEnabled = true;

        [Header("ABS tuning")]
        [SerializeField, Min(0.01f)] private float absSlipThreshold = 0.32f;
        [SerializeField, Range(0f, 1f)] private float absMinimumBrakeScale = 0.12f;
        [SerializeField, Min(0.1f)] private float absReleaseRate = 5f;

        [Header("Traction control tuning")]
        [SerializeField, Min(0.01f)] private float tractionSlipThreshold = 0.22f;
        [SerializeField, Range(0f, 1f)] private float tractionMinimumDriveScale = 0.15f;
        [SerializeField, Min(0.1f)] private float tractionRecoveryRate = 2.5f;
        [SerializeField, Min(0.1f)] private float lowSpeedReferenceMps = 2f;

        [Header("Telemetry")]
        [SerializeField] private float measuredDriveSlip;
        [SerializeField] private float measuredFrontBrakeSlip;
        [SerializeField] private float measuredRearBrakeSlip;
        [SerializeField, Range(0f, 1f)] private float currentDriveScale = 1f;
        [SerializeField, Range(0f, 1f)] private float currentFrontBrakeScale = 1f;
        [SerializeField, Range(0f, 1f)] private float currentRearBrakeScale = 1f;

        private VehicleDrivetrainController vehicle;
        private Rigidbody body;

        public float MeasuredDriveSlip => measuredDriveSlip;
        public float MeasuredFrontBrakeSlip => measuredFrontBrakeSlip;
        public float MeasuredRearBrakeSlip => measuredRearBrakeSlip;
        public float CurrentDriveScale => currentDriveScale;
        public float CurrentFrontBrakeScale => currentFrontBrakeScale;
        public float CurrentRearBrakeScale => currentRearBrakeScale;

        private void Awake()
        {
            vehicle = GetComponent<VehicleDrivetrainController>();
            body = vehicle.Body != null ? vehicle.Body : GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (vehicle == null || body == null)
                return;

            measuredDriveSlip = CalculateDriveSlip();
            measuredFrontBrakeSlip = CalculateBrakeSlip(
                vehicle.FrontLeftWheel, vehicle.FrontRightWheel);
            measuredRearBrakeSlip = CalculateBrakeSlip(
                vehicle.RearLeftWheel, vehicle.RearRightWheel);

            float targetDriveScale = 1f;
            if (tractionControlEnabled && vehicle.ThrottleInput > 0.05f &&
                vehicle.CurrentGear != 0 && measuredDriveSlip > tractionSlipThreshold)
            {
                float excess = Mathf.InverseLerp(
                    tractionSlipThreshold, tractionSlipThreshold * 3f, measuredDriveSlip);
                targetDriveScale = Mathf.Lerp(1f, tractionMinimumDriveScale, excess);
            }

            float targetFrontBrakeScale = 1f;
            float targetRearBrakeScale = 1f;
            // ESC selective braking must also be covered by ABS, even when the driver
            // is not pressing the service-brake pedal.
            if (absEnabled && (vehicle.BrakeInput > 0.05f || vehicle.HasEscBrakeRequest))
            {
                if (measuredFrontBrakeSlip > absSlipThreshold)
                    targetFrontBrakeScale = absMinimumBrakeScale;
                if (measuredRearBrakeSlip > absSlipThreshold)
                    targetRearBrakeScale = absMinimumBrakeScale;
            }

            currentDriveScale = targetDriveScale < currentDriveScale
                ? targetDriveScale
                : Mathf.MoveTowards(currentDriveScale, targetDriveScale,
                    tractionRecoveryRate * Time.fixedDeltaTime);

            currentFrontBrakeScale = targetFrontBrakeScale < currentFrontBrakeScale
                ? targetFrontBrakeScale
                : Mathf.MoveTowards(currentFrontBrakeScale, targetFrontBrakeScale,
                    absReleaseRate * Time.fixedDeltaTime);

            currentRearBrakeScale = targetRearBrakeScale < currentRearBrakeScale
                ? targetRearBrakeScale
                : Mathf.MoveTowards(currentRearBrakeScale, targetRearBrakeScale,
                    absReleaseRate * Time.fixedDeltaTime);

            vehicle.SetAssistScales(
                currentDriveScale, currentFrontBrakeScale, currentRearBrakeScale);
        }

        private float CalculateDriveSlip()
        {
            float vehicleSpeed = Mathf.Abs(transform.InverseTransformDirection(body.velocity).z);
            float maxSlip = 0f;

            if (vehicle.FrontWheelDrive)
            {
                maxSlip = Mathf.Max(maxSlip, WheelSlipRatio(vehicle.FrontLeftWheel, vehicleSpeed));
                maxSlip = Mathf.Max(maxSlip, WheelSlipRatio(vehicle.FrontRightWheel, vehicleSpeed));
            }

            if (vehicle.RearWheelDrive)
            {
                maxSlip = Mathf.Max(maxSlip, WheelSlipRatio(vehicle.RearLeftWheel, vehicleSpeed));
                maxSlip = Mathf.Max(maxSlip, WheelSlipRatio(vehicle.RearRightWheel, vehicleSpeed));
            }

            return maxSlip;
        }

        private float WheelSlipRatio(WheelCollider wheel, float vehicleSpeed)
        {
            if (wheel == null || !wheel.GetGroundHit(out WheelHit hit))
                return 0f;

            float wheelSpeed = Mathf.Abs(wheel.rpm) * (2f * Mathf.PI / 60f) * wheel.radius;
            float denominator = Mathf.Max(vehicleSpeed, lowSpeedReferenceMps);
            return Mathf.Max(0f, (wheelSpeed - vehicleSpeed) / denominator);
        }

        private static float CalculateBrakeSlip(WheelCollider left, WheelCollider right)
        {
            float slip = 0f;
            if (left != null && left.GetGroundHit(out WheelHit leftHit))
                slip = Mathf.Max(slip, Mathf.Abs(leftHit.forwardSlip));
            if (right != null && right.GetGroundHit(out WheelHit rightHit))
                slip = Mathf.Max(slip, Mathf.Abs(rightHit.forwardSlip));
            return slip;
        }

        private void OnDisable()
        {
            if (vehicle != null)
                vehicle.SetAssistScales(1f, 1f, 1f);
        }
    }
}