using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// First-pass EBD, ESC and hill-start-hold logic.
    /// This is an educational prototype and is not a safety-certified controller.
    /// </summary>
    [RequireComponent(typeof(VehicleDrivetrainController))]
    public sealed class VehicleAdvancedAssist : MonoBehaviour
    {
        [Header("EBD")]
        [SerializeField] private bool ebdEnabled = true;
        [SerializeField, Range(0.5f, 0.8f)] private float nominalFrontBrakeBias = 0.62f;
        [SerializeField, Range(0.5f, 1f)] private float minimumRearBrakeScale = 0.55f;
        [SerializeField, Min(0.1f)] private float estimatedMaximumDeceleration = 9f;

        [Header("ESC")]
        [SerializeField] private bool escEnabled = true;
        [SerializeField, Min(0.1f)] private float yawErrorThreshold = 0.22f;
        [SerializeField, Range(0f, 1f)] private float escBrakeReduction = 0.45f;
        [SerializeField, Min(0f)] private float maximumEscBrakeTorqueNm = 1200f;
        [SerializeField, Min(0f)] private float minimumEscSpeedMps = 3f;

        [Header("Hill Start Assist")]
        [SerializeField] private bool hillStartAssistEnabled = true;
        [SerializeField, Min(0f)] private float hillSlopeThreshold = 0.08f;
        [SerializeField, Min(0f)] private float holdBrakeTorque = 1600f;
        [SerializeField, Min(0.1f)] private float maximumHoldSeconds = 2.0f;
        [SerializeField, Min(0f)] private float releaseThrottleThreshold = 0.12f;

        [Header("Telemetry")]
        [SerializeField, Range(0f, 1f)] private float currentEbdRearScale = 1f;
        [SerializeField] private float yawRateError;
        [SerializeField] private bool hillHoldActive;

        private VehicleDrivetrainController vehicle;
        private Rigidbody body;
        private float previousForwardSpeed;
        private float holdTimer;

        public float CurrentEbdRearScale => currentEbdRearScale;
        public float YawRateError => yawRateError;
        public bool HillHoldActive => hillHoldActive;

        private void Awake()
        {
            vehicle = GetComponent<VehicleDrivetrainController>();
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (vehicle == null || body == null)
                return;

            float dt = Time.fixedDeltaTime;
            float forwardSpeed = transform.InverseTransformDirection(body.velocity).z;
            float deceleration = Mathf.Max(0f, (Mathf.Abs(previousForwardSpeed) - Mathf.Abs(forwardSpeed)) / Mathf.Max(dt, 0.0001f));
            previousForwardSpeed = forwardSpeed;

            ApplyEbd(deceleration);
            ApplyEsc(forwardSpeed);
            UpdateHillHold(forwardSpeed, dt);
        }

        private void ApplyEbd(float deceleration)
        {
            float rearScale = 1f;
            if (ebdEnabled && vehicle.BrakeInput > 0.02f)
            {
                float dynamicTransfer = Mathf.Clamp01(deceleration / estimatedMaximumDeceleration);
                float requestedFrontBias = Mathf.Clamp(
                    nominalFrontBrakeBias + dynamicTransfer * 0.12f, nominalFrontBrakeBias, 0.88f);
                rearScale = Mathf.Clamp(
                    (1f - requestedFrontBias) / Mathf.Max(0.01f, 1f - nominalFrontBrakeBias),
                    minimumRearBrakeScale, 1f);
            }

            currentEbdRearScale = rearScale;
            vehicle.SetEbdScales(1f, rearScale);
        }

        private void ApplyEsc(float forwardSpeed)
        {
            float fl = 0f, fr = 0f, rl = 0f, rr = 0f;
            float wheelbase = vehicle.WheelbaseMeters;
            if (escEnabled && Mathf.Abs(forwardSpeed) >= minimumEscSpeedMps &&
                wheelbase > 0.5f && Mathf.Abs(vehicle.SteeringInput) > 0.05f)
            {
                float steerRadians = vehicle.SteeringInput * vehicle.MaxSteerAngleDegrees * Mathf.Deg2Rad;
                float targetYawRate = forwardSpeed * Mathf.Tan(steerRadians) / wheelbase;
                float actualYawRate = transform.InverseTransformDirection(body.angularVelocity).y;
                yawRateError = targetYawRate - actualYawRate;

                if (Mathf.Abs(yawRateError) > yawErrorThreshold)
                {
                    float intervention = Mathf.Clamp01(
                        (Mathf.Abs(yawRateError) - yawErrorThreshold) / (yawErrorThreshold * 2f));
                    float requestedBrakeTorque = maximumEscBrakeTorqueNm * escBrakeReduction * intervention;
                    bool understeer = yawRateError * targetYawRate > 0f;

                    // Prototype heuristic only; validate wheel selection in controlled tests.
                    bool steeringLeft = steerRadians > 0f;
                    if (understeer)
                    {
                        if (steeringLeft) rl = requestedBrakeTorque;
                        else rr = requestedBrakeTorque;
                    }
                    else
                    {
                        if (steeringLeft) fr = requestedBrakeTorque;
                        else fl = requestedBrakeTorque;
                    }
                }
            }
            else
            {
                yawRateError = 0f;
            }

            vehicle.SetEscWheelScales(1f, 1f, 1f, 1f);
            vehicle.SetEscWheelBrakeTorques(fl, fr, rl, rr);
        }

        private void UpdateHillHold(float forwardSpeed, float dt)
        {
            if (!hillStartAssistEnabled)
            {
                hillHoldActive = false;
                holdTimer = 0f;
                vehicle.SetHillHoldBrakeTorque(0f);
                return;
            }

            float gravityAlongVehicle = Mathf.Abs(
                transform.InverseTransformDirection(Physics.gravity).z);
            bool onSlope = gravityAlongVehicle >= hillSlopeThreshold;
            bool nearlyStopped = body.velocity.magnitude < 0.5f;

            if (!hillHoldActive && onSlope && nearlyStopped && vehicle.BrakeInput > 0.1f)
            {
                hillHoldActive = true;
                holdTimer = maximumHoldSeconds;
            }

            if (hillHoldActive)
            {
                if (vehicle.ThrottleInput >= releaseThrottleThreshold || holdTimer <= 0f)
                {
                    hillHoldActive = false;
                    vehicle.SetHillHoldBrakeTorque(0f);
                }
                else
                {
                    holdTimer -= dt;
                    vehicle.SetHillHoldBrakeTorque(holdBrakeTorque);
                }
            }
        }

        private void OnDisable()
        {
            if (vehicle != null)
            {
                vehicle.SetEbdScales(1f, 1f);
                vehicle.SetEscWheelScales(1f, 1f, 1f, 1f);
                vehicle.SetEscWheelBrakeTorques(0f, 0f, 0f, 0f);
                vehicle.SetHillHoldBrakeTorque(0f);
            }
            hillHoldActive = false;
            holdTimer = 0f;
        }
    }
}