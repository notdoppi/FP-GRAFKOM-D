using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Multi-mode 3D camera with interactive navigation:
    /// - Press C (or UI button) to switch between Arcade, Follow Ball, Top-Down, and Free Orbit.
    /// - Hold Right Mouse Button + Drag to orbit around the 3D pinball table.
    /// - Mouse Scroll Wheel to zoom in/out.
    /// </summary>
    public class CameraRigController : MonoBehaviour
    {
        public enum CameraMode
        {
            ClassicArcade,
            FollowBall,
            TopDown,
            FreeOrbit
        }

        [Header("Targets")]
        public Transform tableCenter;
        public Transform ballTarget;

        [Header("Camera Settings")]
        public CameraMode currentMode = CameraMode.ClassicArcade;
        public float transitionSpeed = 6f;
        public float orbitSensitivity = 3.2f;
        public float zoomSensitivity = 6f;
        public float minDistance = 9f;
        public float maxDistance = 28f;

        private float orbitYaw = 0f;
        private float orbitPitch = 52f;
        private float orbitDistance = 18.5f;
        private float zoomOffset = 0f;

        public string CurrentModeLabel
        {
            get
            {
                switch (currentMode)
                {
                    case CameraMode.ClassicArcade: return "Arcade 3D";
                    case CameraMode.FollowBall: return "Follow Ball";
                    case CameraMode.TopDown: return "Top-Down";
                    case CameraMode.FreeOrbit: return "Free Orbit";
                    default: return "Arcade 3D";
                }
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                CycleCameraMode();
            }

            // Mouse Scroll Wheel zoom in any mode
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                if (currentMode == CameraMode.FreeOrbit)
                {
                    orbitDistance = Mathf.Clamp(orbitDistance - scroll * zoomSensitivity, minDistance, maxDistance);
                }
                else
                {
                    zoomOffset = Mathf.Clamp(zoomOffset - scroll * zoomSensitivity, -5f, 6f);
                }
            }

            // Right Mouse Button drag switches seamlessly into Free Orbit navigation
            if (Input.GetMouseButton(1))
            {
                if (currentMode != CameraMode.FreeOrbit)
                {
                    SyncOrbitFromCurrentTransform();
                    currentMode = CameraMode.FreeOrbit;
                    NotifyHUD();
                }

                orbitYaw += Input.GetAxis("Mouse X") * orbitSensitivity;
                orbitPitch = Mathf.Clamp(orbitPitch - Input.GetAxis("Mouse Y") * orbitSensitivity, 18f, 84f);
            }
        }

        private void LateUpdate()
        {
            Vector3 focus = tableCenter != null ? tableCenter.position : Vector3.zero;
            Vector3 desiredPos;
            Vector3 desiredLookAt = focus;

            switch (currentMode)
            {
                case CameraMode.ClassicArcade:
                    desiredPos = focus + new Vector3(0f, 14.5f + zoomOffset * 0.6f, -13.5f - zoomOffset * 0.6f);
                    desiredLookAt = focus + new Vector3(0f, -0.5f, -0.5f);
                    break;

                case CameraMode.FollowBall:
                    Vector3 bPos = ballTarget != null ? ballTarget.position : focus;
                    float relZ = Mathf.Clamp(bPos.z - focus.z, -7.5f, 7.5f);
                    float relX = Mathf.Clamp(bPos.x - focus.x, -3.5f, 3.5f);
                    desiredPos = new Vector3(focus.x + relX * 0.45f, focus.y + 11.5f + zoomOffset * 0.5f, focus.z + relZ - 9.2f - zoomOffset * 0.4f);
                    desiredLookAt = new Vector3(focus.x + relX * 0.55f, bPos.y, focus.z + relZ + 0.8f);
                    break;

                case CameraMode.TopDown:
                    desiredPos = focus + new Vector3(0f, 22.5f + zoomOffset, -2.5f);
                    desiredLookAt = focus + new Vector3(0f, 0f, -0.2f);
                    break;

                case CameraMode.FreeOrbit:
                default:
                    Quaternion rot = Quaternion.Euler(orbitPitch, orbitYaw, 0f);
                    desiredPos = focus + rot * new Vector3(0f, 0f, -orbitDistance);
                    desiredLookAt = focus;
                    break;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * transitionSpeed);
            Quaternion targetRot = Quaternion.LookRotation((desiredLookAt - transform.position).normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * transitionSpeed);
        }

        public void CycleCameraMode()
        {
            int next = ((int)currentMode + 1) % 4;
            currentMode = (CameraMode)next;
            zoomOffset = 0f;
            if (currentMode == CameraMode.FreeOrbit)
            {
                orbitYaw = 28f;
                orbitPitch = 46f;
                orbitDistance = 19f;
            }
            NotifyHUD();
        }

        private void SyncOrbitFromCurrentTransform()
        {
            Vector3 focus = tableCenter != null ? tableCenter.position : Vector3.zero;
            Vector3 offset = transform.position - focus;
            orbitDistance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
            Vector3 euler = Quaternion.LookRotation(-offset.normalized).eulerAngles;
            orbitYaw = euler.y;
            orbitPitch = Mathf.Clamp(euler.x, 18f, 84f);
        }

        private void NotifyHUD()
        {
            if (PinballGameManager.Instance != null && PinballGameManager.Instance.hud != null)
            {
                PinballGameManager.Instance.hud.UpdateHUD();
                PinballGameManager.Instance.hud.ShowBanner($"KAMERA: {CurrentModeLabel.ToUpper()}", new Color(0.5f, 0.85f, 1f));
            }
        }
    }
}
