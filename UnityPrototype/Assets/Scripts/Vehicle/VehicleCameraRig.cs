using UnityEngine;

namespace AutoLifeSimulator.Vehicle
{
    /// <summary>Three camera modes for the playable driving prototype.</summary>
    public sealed class VehicleCameraRig : MonoBehaviour
    {
        public enum CameraMode { ThirdPerson, FirstPerson, FreeOrbit }

        [SerializeField] private Transform target;
        [SerializeField] private Transform firstPersonAnchor;
        [SerializeField] private CameraMode mode = CameraMode.ThirdPerson;
        [SerializeField] private float followDistance = 7.5f;
        [SerializeField] private float followHeight = 3.2f;
        [SerializeField] private float lookHeight = 0.8f;
        [SerializeField] private float orbitSensitivity = 2.2f;
        [SerializeField] private float zoomSensitivity = 1.5f;
        private float yaw;
        private float pitch = 16f;
        private float distance = 7.5f;

        public CameraMode Mode => mode;

        private void Start()
        {
            if (target != null) yaw = target.eulerAngles.y;
            distance = followDistance;
        }

        public void NextMode()
        {
            mode = (CameraMode)(((int)mode + 1) % 3);
        }

        public void SetThirdPerson() => mode = CameraMode.ThirdPerson;
        public void SetFirstPerson() => mode = CameraMode.FirstPerson;
        public void SetFreeOrbit() => mode = CameraMode.FreeOrbit;

        private void LateUpdate()
        {
            if (target == null) return;
            if (mode == CameraMode.FirstPerson && firstPersonAnchor != null)
            {
                transform.SetPositionAndRotation(firstPersonAnchor.position, firstPersonAnchor.rotation);
                return;
            }

            if (mode == CameraMode.ThirdPerson)
            {
                Vector3 lookAt = target.position + Vector3.up * lookHeight;
                Quaternion rotation = Quaternion.Euler(pitch, target.eulerAngles.y, 0f);
                Vector3 desired = lookAt - rotation * Vector3.forward * followDistance + Vector3.up * followHeight * 0.35f;
                transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 5f);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookAt - transform.position), Time.deltaTime * 6f);
                return;
            }

            float dragX = Input.GetAxis("Mouse X");
            float dragY = Input.GetAxis("Mouse Y");
            float zoom = Input.mouseScrollDelta.y;
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.position.x > Screen.width * 0.35f && touch.phase == TouchPhase.Moved)
                {
                    dragX = touch.deltaPosition.x * 0.025f;
                    dragY = touch.deltaPosition.y * 0.025f;
                }
            }
            else if (Input.touchCount >= 2)
            {
                Touch first = Input.GetTouch(0);
                Touch second = Input.GetTouch(1);
                Vector2 firstPrev = first.position - first.deltaPosition;
                Vector2 secondPrev = second.position - second.deltaPosition;
                float previousGap = Vector2.Distance(firstPrev, secondPrev);
                float currentGap = Vector2.Distance(first.position, second.position);
                zoom = (currentGap - previousGap) * 0.02f;
            }
            yaw += dragX * orbitSensitivity;
            pitch -= dragY * orbitSensitivity;
            pitch = Mathf.Clamp(pitch, 5f, 75f);
            distance = Mathf.Clamp(distance - zoom * zoomSensitivity, 3f, 18f);
            Vector3 pivot = target.position + Vector3.up * lookHeight;
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 position = pivot - orbit * Vector3.forward * distance;
            transform.position = Vector3.Lerp(transform.position, position, Time.deltaTime * 8f);
            transform.rotation = Quaternion.LookRotation(pivot - transform.position);
        }
    }
}