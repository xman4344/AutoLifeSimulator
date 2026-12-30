using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>
    /// Applies a consistent starter setup to four WheelColliders.
    /// Values are placeholders and must be calibrated for the chosen vehicle.
    /// </summary>
    public sealed class WheelColliderSetup : MonoBehaviour
    {
        [SerializeField] private WheelCollider[] wheels;
        [SerializeField, Min(0.05f)] private float wheelRadius = 0.34f;
        [SerializeField, Min(0.01f)] private float suspensionDistance = 0.18f;
        [SerializeField, Min(1000f)] private float spring = 35000f;
        [SerializeField, Min(100f)] private float damper = 4500f;
        [SerializeField, Range(0f, 1f)] private float targetPosition = 0.5f;
        [SerializeField, Min(0.1f)] private float forwardStiffness = 1f;
        [SerializeField, Min(0.1f)] private float sidewaysStiffness = 1f;

        [ContextMenu("Apply Starter Wheel Setup")]
        public void ApplySetup()
        {
            if (wheels == null)
                return;

            foreach (WheelCollider wheel in wheels)
            {
                if (wheel == null)
                    continue;

                wheel.radius = wheelRadius;
                wheel.suspensionDistance = suspensionDistance;

                JointSpring suspension = wheel.suspensionSpring;
                suspension.spring = spring;
                suspension.damper = damper;
                suspension.targetPosition = targetPosition;
                wheel.suspensionSpring = suspension;

                WheelFrictionCurve forward = wheel.forwardFriction;
                forward.stiffness = forwardStiffness;
                wheel.forwardFriction = forward;

                WheelFrictionCurve sideways = wheel.sidewaysFriction;
                sideways.stiffness = sidewaysStiffness;
                wheel.sidewaysFriction = sideways;
            }
        }
    }
}