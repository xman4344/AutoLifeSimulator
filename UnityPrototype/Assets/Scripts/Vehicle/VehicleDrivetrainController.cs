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

        [Header("Engine")]
        [SerializeField, Min(100f)] private float idleRpm = 850f;
        [SerializeField, Min(1000f)] private float redlineRpm = 6500f;
        [SerializeField, Min(1f)] private float peakTorqueNm = 220f;
        [SerializeField] private AnimationCurve torqueCurve = new AnimationCurve(
            new Keyframe(0f, 0.65f),
            new Keyframe(0.35f, 1f),
            new Keyframe(0.7f, 0.92f),
            new Keyframe(1f, 0.65f));
        [SerializeField, Min(0.1f)] private float rpmResponse = 5f;

        [Header("Driver controls")]
        [SerializeField, Range(10f, 45f)] private float maxSteerAngle = 30f;
        [SerializeField, Min(0f)] private float serviceBrakeTorque = 1800f;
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

        public float EngineRpm => engineRpm;
        public float EngineTorqueNm => engineTorqueNm;
        public int CurrentGear => currentGear;
        public float SpeedKph => body != null ? body.velocity.magnitude * 3.6f : 0f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = centerOfMassOffset;
            engineRpm = idleRpm;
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

        /// <summary>Gear 0 is reverse, gear 1..N are forward gears. Neutral is not implemented yet.</summary>
        public void SelectGear(int gear)
        {
            currentGear = Mathf.Clamp(gear, 0, forwardGearRatios.Length);
        }

        public void SetClutch(float engagement)
        {
            clutchEngagement = Mathf.Clamp01(engagement);
        }

        private void FixedUpdate()
        {
            if (!HasRequiredWheels())
                return;

            frontLeft.steerAngle = steeringInput * maxSteerAngle;
            frontRight.steerAngle = steeringInput * maxSteerAngle;

            float drivenWheelRpm = GetDrivenWheelRpm();
            float ratio = GetCurrentGearRatio() * finalDriveRatio;
            float coupledRpm = Mathf.Abs(drivenWheelRpm * ratio);
            float freeRevRpm = Mathf.Lerp(idleRpm, redlineRpm, throttleInput);

            float targetRpm = clutchEngagement < 0.02f
                ? freeRevRpm
                : Mathf.Max(idleRpm, Mathf.Lerp(freeRevRpm, coupledRpm, clutchEngagement));

            engineRpm = Mathf.Clamp(
                Mathf.Lerp(engineRpm, targetRpm, 1f - Mathf.Exp(-rpmResponse * Time.fixedDeltaTime)),
                idleRpm,
                redlineRpm);

            float normalizedRpm = Mathf.InverseLerp(idleRpm, redlineRpm, engineRpm);
            engineTorqueNm = peakTorqueNm * Mathf.Max(0f, torqueCurve.Evaluate(normalizedRpm)) * throttleInput;

            float wheelTorque = 0f;
            float gearRatio = GetCurrentGearRatio();
            wheelTorque = engineTorqueNm * gearRatio * finalDriveRatio * clutchEngagement;

            ApplyDriveTorque(wheelTorque);
            ApplyBrakes();
        }

        private float GetCurrentGearRatio()
        {
            if (currentGear == 0)
                return -reverseGearRatio;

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
            float perWheelTorque = drivenAxles > 0 ? totalTorque / (drivenAxles * 2f) : 0f;

            frontLeft.motorTorque = frontWheelDrive ? perWheelTorque : 0f;
            frontRight.motorTorque = frontWheelDrive ? perWheelTorque : 0f;
            rearLeft.motorTorque = rearWheelDrive ? perWheelTorque : 0f;
            rearRight.motorTorque = rearWheelDrive ? perWheelTorque : 0f;
        }

        private void ApplyBrakes()
        {
            float brakeTorque = brakeInput * serviceBrakeTorque;
            frontLeft.brakeTorque = brakeTorque;
            frontRight.brakeTorque = brakeTorque;
            rearLeft.brakeTorque = Mathf.Max(brakeTorque, handbrake ? handbrakeTorque : 0f);
            rearRight.brakeTorque = Mathf.Max(brakeTorque, handbrake ? handbrakeTorque : 0f);
        }

        private bool HasRequiredWheels()
        {
            return frontLeft != null && frontRight != null && rearLeft != null && rearRight != null;
        }

        private void ValidateWheelSetup()
        {
            if (!HasRequiredWheels())
                Debug.LogError("VehicleDrivetrainController: assign all four WheelColliders in the Inspector.", this);

            if (frontWheelDrive == false && rearWheelDrive == false)
                Debug.LogWarning("VehicleDrivetrainController: no driven axle is enabled.", this);
        }
    }
}