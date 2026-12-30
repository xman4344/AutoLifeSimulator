using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// First-pass WheelCollider vehicle controller with a small, explicit drivetrain model.
    /// This is a prototype foundation: tune all values against a real vehicle reference.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleDrivetrainController : MonoBehaviour
    {
        [Header("Wheel colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Vehicle body")]
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.35f, 0.05f);

        [Header("Drive layout")]
        [SerializeField] private bool frontWheelDrive;
        [SerializeField] private bool rearWheelDrive = true;
        [SerializeField, Min(0.1f)] private float finalDriveRatio = 3.9f;
        [SerializeField] private float[] forwardGearRatios = { 3.2f, 2.1f, 1.45f, 1.0f, 0.82f };
        [SerializeField, Min(0.1f)] private float reverseGearRatio = 3.0f;
        [SerializeField, Range(0f, 1f)] private float clutchEngagement = 1f;

        [Header("Differential approximation")]
        [SerializeField, Range(0f, 1f)] private float frontDifferentialLock;
        [SerializeField, Range(0f, 1f)] private float rearDifferentialLock;
        [SerializeField, Min(0f)] private float differentialCouplingGain = 0.8f;
        [SerializeField, Range(0f, 1f)] private float maximumTorqueBiasFraction = 0.35f;

        [Header("Engine model")]
        [SerializeField] private VehicleEngineModel engine;

        [Header("Driver controls")]
        [SerializeField, Range(10f, 45f)] private float maxSteerAngle = 30f;
        [SerializeField, Min(0f)] private float serviceBrakeTorque = 1800f;
        [SerializeField, Range(0.5f, 0.8f)] private float frontBrakeBias = 0.62f;
        [SerializeField, Min(0f)] private float handbrakeTorque = 3000f;

        [Header("Runtime telemetry (read only)")]
        [SerializeField] private float engineRpm;
        [SerializeField] private float engineTorqueNm;
        [SerializeField] private int currentGear = 1;
        [SerializeField] private float throttleInput;
        [SerializeField] private float brakeInput;
        [SerializeField] private float steeringInput;

        private Rigidbody body;
        private bool handbrake;
        private float tractionControlScale = 1f;
        private float frontAbsScale = 1f;
        private float rearAbsScale = 1f;
        private float frontEbdScale = 1f;
        private float rearEbdScale = 1f;
        private float frontLeftEscScale = 1f;
        private float frontRightEscScale = 1f;
        private float rearLeftEscScale = 1f;
        private float rearRightEscScale = 1f;
        private float hillHoldBrakeTorque;
        private float frontLeftEscBrakeTorque;
        private float frontRightEscBrakeTorque;
        private float rearLeftEscBrakeTorque;
        private float rearRightEscBrakeTorque;

        public float EngineRpm => engineRpm;
        public float EngineTorqueNm => engineTorqueNm;
        public int CurrentGear => currentGear;
        public float SpeedKph => body != null ? body.velocity.magnitude * 3.6f : 0f;
        public float ThrottleInput => throttleInput;
        public float BrakeInput => brakeInput;
        public Rigidbody Body => body;
        public WheelCollider FrontLeftWheel => frontLeft;
        public WheelCollider FrontRightWheel => frontRight;
        public WheelCollider RearLeftWheel => rearLeft;
        public WheelCollider RearRightWheel => rearRight;
        public bool FrontWheelDrive => frontWheelDrive;
        public bool RearWheelDrive => rearWheelDrive;
        public float SteeringInput => steeringInput;
        public float MaxSteerAngleDegrees => maxSteerAngle;
        public float FrontBrakeBias => frontBrakeBias;
        public bool HasEscBrakeRequest =>
            frontLeftEscBrakeTorque > 0.01f || frontRightEscBrakeTorque > 0.01f ||
            rearLeftEscBrakeTorque > 0.01f || rearRightEscBrakeTorque > 0.01f;
        public float WheelbaseMeters => frontLeft != null && rearLeft != null
            ? Mathf.Abs(transform.InverseTransformPoint(frontLeft.transform.position).z - transform.InverseTransformPoint(rearLeft.transform.position).z)
            : 0f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = centerOfMassOffset;
            if (engine == null)
                engine = GetComponent<VehicleEngineModel>();
            ValidateWheelSetup();
        }

        /// <summary>Call from the input layer. Values are clamped to -1..1.</summary>
        public void SetDriverInput(float throttle, float brake, float steering, bool handbrakePressed)
        {
            throttleInput = Mathf.Clamp01(throttle);
            brakeInput = Mathf.Clamp01(brake);
            steeringInput = Mathf.Clamp(steering, -1f, 1f);
            handbrake = handbrakePressed;
        }

        /// <summary>Gear -1 is reverse, 0 is neutral, and 1..N are forward gears.</summary>
        public void SelectGear(int gear)
        {
            int maxGear = forwardGearRatios == null ? 0 : forwardGearRatios.Length;
            currentGear = Mathf.Clamp(gear, -1, maxGear);
        }

        public void SetClutch(float engagement)
        {
            clutchEngagement = Mathf.Clamp01(engagement);
        }

        /// <summary>Assist scales are supplied by the optional ABS/TCS component.</summary>
        public void SetAssistScales(float driveScale, float frontBrakeScale, float rearBrakeScale)
        {
            tractionControlScale = Mathf.Clamp01(driveScale);
            frontAbsScale = Mathf.Clamp01(frontBrakeScale);
            rearAbsScale = Mathf.Clamp01(rearBrakeScale);
        }

        public void SetEbdScales(float frontScale, float rearScale)
        {
            frontEbdScale = Mathf.Clamp01(frontScale);
            rearEbdScale = Mathf.Clamp01(rearScale);
        }

        public void SetEscWheelScales(float fl, float fr, float rl, float rr)
        {
            frontLeftEscScale = Mathf.Clamp(fl, 0f, 2f);
            frontRightEscScale = Mathf.Clamp(fr, 0f, 2f);
            rearLeftEscScale = Mathf.Clamp(rl, 0f, 2f);
            rearRightEscScale = Mathf.Clamp(rr, 0f, 2f);
        }

        public void SetHillHoldBrakeTorque(float torque)
        {
            hillHoldBrakeTorque = Mathf.Max(0f, torque);
        }

        /// <summary>Independent ESC brake requests in Nm, applied even without pedal input.</summary>
        public void SetEscWheelBrakeTorques(float fl, float fr, float rl, float rr)
        {
            frontLeftEscBrakeTorque = Mathf.Max(0f, fl);
            frontRightEscBrakeTorque = Mathf.Max(0f, fr);
            rearLeftEscBrakeTorque = Mathf.Max(0f, rl);
            rearRightEscBrakeTorque = Mathf.Max(0f, rr);
        }

        private void FixedUpdate()
        {
            if (!HasRequiredWheels())
                return;

            frontLeft.steerAngle = steeringInput * maxSteerAngle;
            frontRight.steerAngle = steeringInput * maxSteerAngle;

            float drivenWheelRpm = GetDrivenWheelRpm();
            float gearRatio = GetCurrentGearRatio();
            float totalRatio = Mathf.Abs(gearRatio * finalDriveRatio);
            float coupledEngineRpm = Mathf.Abs(drivenWheelRpm) * totalRatio;
            float clutchTorque = engine != null
                ? engine.Step(throttleInput, clutchEngagement, coupledEngineRpm, currentGear == 0, Time.fixedDeltaTime)
                : 0f;

            engineRpm = engine != null ? engine.Rpm : 0f;
            engineTorqueNm = engine != null ? engine.CombustionTorqueNm : 0f;
            float wheelTorque = clutchTorque * gearRatio * finalDriveRatio;

            ApplyDriveTorque(wheelTorque * tractionControlScale);
            ApplyBrakes();
        }

        private float GetCurrentGearRatio()
        {
            if (currentGear == -1)
                return -reverseGearRatio;
            if (currentGear == 0)
                return 0f;

            if (forwardGearRatios == null || forwardGearRatios.Length == 0)
                return 0f;

            int index = Mathf.Clamp(currentGear - 1, 0, forwardGearRatios.Length - 1);
            return forwardGearRatios[index];
        }

        private float GetDrivenWheelRpm()
        {
            float sum = 0f;
            int count = 0;

            if (frontWheelDrive)
            {
                sum += frontLeft.rpm + frontRight.rpm;
                count += 2;
            }

            if (rearWheelDrive)
            {
                sum += rearLeft.rpm + rearRight.rpm;
                count += 2;
            }

            return count > 0 ? sum / count : 0f;
        }

        private void ApplyDriveTorque(float totalTorque)
        {
            int drivenAxles = (frontWheelDrive ? 1 : 0) + (rearWheelDrive ? 1 : 0);
            float axleTorque = drivenAxles > 0 ? totalTorque / drivenAxles : 0f;

            if (frontWheelDrive)
            {
                DifferentialTorqueModel.Split(
                    axleTorque, frontLeft.rpm, frontRight.rpm,
                    frontDifferentialLock, differentialCouplingGain, maximumTorqueBiasFraction,
                    out float leftTorque, out float rightTorque);
                frontLeft.motorTorque = leftTorque;
                frontRight.motorTorque = rightTorque;
            }
            else
            {
                frontLeft.motorTorque = 0f;
                frontRight.motorTorque = 0f;
            }

            if (rearWheelDrive)
            {
                DifferentialTorqueModel.Split(
                    axleTorque, rearLeft.rpm, rearRight.rpm,
                    rearDifferentialLock, differentialCouplingGain, maximumTorqueBiasFraction,
                    out float leftTorque, out float rightTorque);
                rearLeft.motorTorque = leftTorque;
                rearRight.motorTorque = rightTorque;
            }
            else
            {
                rearLeft.motorTorque = 0f;
                rearRight.motorTorque = 0f;
            }
        }

        private void ApplyBrakes()
        {
            float frontPerWheelBias = frontBrakeBias * 2f;
            float rearPerWheelBias = (1f - frontBrakeBias) * 2f;
            float baseFront = brakeInput * serviceBrakeTorque * frontPerWheelBias * frontAbsScale * frontEbdScale;
            float baseRear = brakeInput * serviceBrakeTorque * rearPerWheelBias * rearAbsScale * rearEbdScale;
            float frontHold = hillHoldBrakeTorque;
            float rearHold = Mathf.Max(handbrake ? handbrakeTorque : 0f, hillHoldBrakeTorque);
            frontLeft.brakeTorque = Mathf.Max(baseFront * frontLeftEscScale, Mathf.Max(frontHold, frontLeftEscBrakeTorque * frontAbsScale));
            frontRight.brakeTorque = Mathf.Max(baseFront * frontRightEscScale, Mathf.Max(frontHold, frontRightEscBrakeTorque * frontAbsScale));
            rearLeft.brakeTorque = Mathf.Max(baseRear * rearLeftEscScale, Mathf.Max(rearHold, rearLeftEscBrakeTorque * rearAbsScale));
            rearRight.brakeTorque = Mathf.Max(baseRear * rearRightEscScale, Mathf.Max(rearHold, rearRightEscBrakeTorque * rearAbsScale));
        }

        private bool HasRequiredWheels()
        {
            return frontLeft != null && frontRight != null && rearLeft != null && rearRight != null;
        }

        private void ValidateWheelSetup()
        {
            if (!HasRequiredWheels())
                Debug.LogError("VehicleDrivetrainController: assign all four WheelColliders in the Inspector.", this);
            if (engine == null)
                Debug.LogError("VehicleDrivetrainController: add VehicleEngineModel to the vehicle root and assign it.", this);

            if (frontWheelDrive == false && rearWheelDrive == false)
                Debug.LogWarning("VehicleDrivetrainController: no driven axle is enabled.", this);
        }
    }
}