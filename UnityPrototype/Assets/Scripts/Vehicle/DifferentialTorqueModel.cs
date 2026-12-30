using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Approximate axle differential torque allocator.
    /// Open mode gives equal torque. Limited-slip mode adds a bounded
    /// speed-difference coupling torque; it is not a full clutch-pack or
    /// helical-gear differential simulation.
    /// </summary>
    public static class DifferentialTorqueModel
    {
        /// <param name="axleTorqueNm">Total torque supplied to this axle.</param>
        /// <param name="leftWheelRpm">Signed left WheelCollider RPM.</param>
        /// <param name="rightWheelRpm">Signed right WheelCollider RPM.</param>
        /// <param name="lockStrength">0 = open differential, 1 = strongest configured coupling.</param>
        /// <param name="couplingGain">Coupling torque per RPM of wheel-speed difference.</param>
        /// <param name="maxBiasFraction">Maximum fraction of half-axle torque transferable between sides.</param>
        public static void Split(
            float axleTorqueNm,
            float leftWheelRpm,
            float rightWheelRpm,
            float lockStrength,
            float couplingGain,
            float maxBiasFraction,
            out float leftTorqueNm,
            out float rightTorqueNm)
        {
            float half = axleTorqueNm * 0.5f;
            float strength = Mathf.Clamp01(lockStrength);
            float maxTransfer = Mathf.Abs(half) * Mathf.Clamp01(maxBiasFraction) * strength;
            float speedDifference = rightWheelRpm - leftWheelRpm;
            float coupling = Mathf.Clamp(speedDifference * Mathf.Max(0f, couplingGain), -maxTransfer, maxTransfer);

            // Reverse the coupling direction when axle torque is reversed.
            coupling *= Mathf.Sign(axleTorqueNm);
            leftTorqueNm = half + coupling;
            rightTorqueNm = half - coupling;
        }
    }
}