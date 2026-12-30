using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Writes fixed-interval vehicle and assist telemetry to a CSV file
    /// under Application.persistentDataPath for controlled test review.
    /// </summary>
    [RequireComponent(typeof(VehicleDrivetrainController))]
    public sealed class VehicleTestTelemetryLogger : MonoBehaviour
    {
        [SerializeField, Min(0.02f)] private float sampleIntervalSeconds = 0.1f;
        [SerializeField] private bool startOnPlay = true;

        private VehicleDrivetrainController vehicle;
        private VehicleStabilityAssist stabilityAssist;
        private VehicleAdvancedAssist advancedAssist;
        private StreamWriter writer;
        private float sampleTimer;
        private string currentFilePath;

        public string CurrentFilePath => currentFilePath;
        public bool IsLogging => writer != null;

        private void Awake()
        {
            vehicle = GetComponent<VehicleDrivetrainController>();
            stabilityAssist = GetComponent<VehicleStabilityAssist>();
            advancedAssist = GetComponent<VehicleAdvancedAssist>();
        }

        private void Start()
        {
            if (startOnPlay)
                StartLogging();
        }

        public void StartLogging()
        {
            if (writer != null)
                return;

            try
            {
                string fileName = "AutoLife_vehicle_test_" +
                    DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".csv";
                currentFilePath = Path.Combine(Application.persistentDataPath, fileName);
                writer = new StreamWriter(currentFilePath, false, Encoding.UTF8);
                writer.WriteLine("utc_time,elapsed_s,speed_kph,engine_rpm,engine_torque_nm,gear,throttle,brake,steering,front_abs_scale,rear_abs_scale,drive_scale,front_slip,rear_slip,drive_slip,ebd_rear_scale,yaw_error,hill_hold,fl_rpm,fr_rpm,rl_rpm,rr_rpm,fl_brake_nm,fr_brake_nm,rl_brake_nm,rr_brake_nm,grounded_wheels");
                writer.Flush();
                sampleTimer = 0f;
                Debug.Log("Vehicle test telemetry started: " + currentFilePath, this);
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not start vehicle telemetry logging: " + exception.Message, this);
                StopLogging();
            }
        }

        public void StopLogging()
        {
            if (writer == null)
                return;

            writer.Flush();
            writer.Dispose();
            writer = null;
            Debug.Log("Vehicle test telemetry saved: " + currentFilePath, this);
        }

        private void FixedUpdate()
        {
            if (writer == null)
                return;

            sampleTimer += Time.fixedDeltaTime;
            if (sampleTimer < sampleIntervalSeconds)
                return;

            sampleTimer = 0f;
            WriteSample();
        }

        private void WriteSample()
        {
            WheelCollider fl = vehicle.FrontLeftWheel;
            WheelCollider fr = vehicle.FrontRightWheel;
            WheelCollider rl = vehicle.RearLeftWheel;
            WheelCollider rr = vehicle.RearRightWheel;

            float frontSlip = stabilityAssist != null ? stabilityAssist.MeasuredFrontBrakeSlip : 0f;
            float rearSlip = stabilityAssist != null ? stabilityAssist.MeasuredRearBrakeSlip : 0f;
            float driveSlip = stabilityAssist != null ? stabilityAssist.MeasuredDriveSlip : 0f;
            float frontAbs = stabilityAssist != null ? stabilityAssist.CurrentFrontBrakeScale : 1f;
            float rearAbs = stabilityAssist != null ? stabilityAssist.CurrentRearBrakeScale : 1f;
            float driveScale = stabilityAssist != null ? stabilityAssist.CurrentDriveScale : 1f;
            float ebdRear = advancedAssist != null ? advancedAssist.CurrentEbdRearScale : 1f;
            float yawError = advancedAssist != null ? advancedAssist.YawRateError : 0f;
            int grounded = Grounded(fl) + Grounded(fr) + Grounded(rl) + Grounded(rr);

            string[] values =
            {
                DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture),
                F(Time.time),
                F(vehicle.SpeedKph),
                F(vehicle.EngineRpm),
                F(vehicle.EngineTorqueNm),
                vehicle.CurrentGear.ToString(CultureInfo.InvariantCulture),
                F(vehicle.ThrottleInput),
                F(vehicle.BrakeInput),
                F(vehicle.SteeringInput),
                F(frontAbs),
                F(rearAbs),
                F(driveScale),
                F(frontSlip),
                F(rearSlip),
                F(driveSlip),
                F(ebdRear),
                F(yawError),
                advancedAssist != null && advancedAssist.HillHoldActive ? "1" : "0",
                F(fl != null ? fl.rpm : 0f),
                F(fr != null ? fr.rpm : 0f),
                F(rl != null ? rl.rpm : 0f),
                F(rr != null ? rr.rpm : 0f),
                F(fl != null ? fl.brakeTorque : 0f),
                F(fr != null ? fr.brakeTorque : 0f),
                F(rl != null ? rl.brakeTorque : 0f),
                F(rr != null ? rr.brakeTorque : 0f),
                grounded.ToString(CultureInfo.InvariantCulture)
            };

            writer.WriteLine(string.Join(",", values));
            writer.Flush();
        }

        private static int Grounded(WheelCollider wheel)
        {
            return wheel != null && wheel.GetGroundHit(out _) ? 1 : 0;
        }

        private static string F(float value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }

        private void OnDisable()
        {
            StopLogging();
        }

        private void OnDestroy()
        {
            StopLogging();
        }
    }
}