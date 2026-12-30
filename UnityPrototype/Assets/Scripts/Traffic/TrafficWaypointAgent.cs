using UnityEngine;

namespace AutoLifeSimulator.Traffic
{
    /// <summary>
    /// Lightweight waypoint traffic car. Uses no NavMesh and is intended for
    /// low-density background traffic on mobile; assign a loop of road waypoints.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficWaypointAgent : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(1f)] private float cruiseSpeedKph = 28f;
        [SerializeField, Min(0.1f)] private float turnSpeedDegrees = 90f;
        [SerializeField, Min(0.5f)] private float waypointRadius = 3f;
        [SerializeField, Min(1f)] private float obstacleCheckDistance = 8f;
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField, Min(0f)] private float acceleration = 4f;

        private Rigidbody body;
        private int targetIndex;
        private float speed;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            Transform target = waypoints[targetIndex];
            if (target == null) { AdvanceWaypoint(); return; }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude <= waypointRadius * waypointRadius)
            {
                AdvanceWaypoint();
                return;
            }

            Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            body.MoveRotation(Quaternion.RotateTowards(body.rotation, desired, turnSpeedDegrees * Time.fixedDeltaTime));

            bool blocked = Physics.Raycast(transform.position + Vector3.up * 0.7f,
                transform.forward, obstacleCheckDistance, obstacleMask, QueryTriggerInteraction.Ignore);
            float targetSpeed = blocked ? 0f : cruiseSpeedKph / 3.6f;
            speed = Mathf.MoveTowards(speed, targetSpeed, acceleration * Time.fixedDeltaTime);
            Vector3 desiredVelocity = transform.forward * speed;
            body.velocity = new Vector3(desiredVelocity.x, body.velocity.y, desiredVelocity.z);
        }

        private void AdvanceWaypoint() => targetIndex = (targetIndex + 1) % waypoints.Length;

        private void OnDisable()
        {
            if (body != null) body.velocity = Vector3.zero;
            speed = 0f;
        }
    }
}
