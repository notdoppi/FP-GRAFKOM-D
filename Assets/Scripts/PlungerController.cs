using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Spring-loaded plunger demonstrating Translation transformation (pull-back & launch).
    /// Supports Keyboard (Space) and UI Mouse button hold/release.
    /// </summary>
    public class PlungerController : MonoBehaviour
    {
        [Header("Launch Settings")]
        public float minLaunchForce = 16f;
        public float maxLaunchForce = 34f;
        public float chargeSpeed = 1.25f;
        public float maxPullDistance = 1.1f;

        [Header("Visual Reference")]
        public Transform plungerRodVisual;
        public Transform springVisual;

        public float ChargeRatio { get; private set; }

        private Vector3 rodRestLocalPos;
        private Vector3 springRestLocalScale;
        private Rigidbody ballInLane;
        private bool isCharging;
        private bool uiLaunchHeld;

        private void Start()
        {
            if (plungerRodVisual != null)
            {
                rodRestLocalPos = plungerRodVisual.localPosition;
            }
            if (springVisual != null)
            {
                springRestLocalScale = springVisual.localScale;
            }
        }

        private void Update()
        {
            if (PinballGameManager.Instance != null && PinballGameManager.Instance.IsGameOver)
            {
                ChargeRatio = 0f;
                UpdatePlungerVisuals();
                return;
            }

            bool holding = Input.GetKey(KeyCode.Space) || uiLaunchHeld;

            if (holding)
            {
                isCharging = true;
                ChargeRatio = Mathf.Clamp01(ChargeRatio + chargeSpeed * Time.deltaTime);
            }
            else if (isCharging)
            {
                LaunchBall();
                isCharging = false;
                ChargeRatio = 0f;
            }

            UpdatePlungerVisuals();
        }

        private void UpdatePlungerVisuals()
        {
            // Translation along local -Z while pulling back
            if (plungerRodVisual != null)
            {
                Vector3 targetPos = rodRestLocalPos + new Vector3(0f, 0f, -ChargeRatio * maxPullDistance);
                plungerRodVisual.localPosition = Vector3.Lerp(plungerRodVisual.localPosition, targetPos, Time.deltaTime * 22f);
            }

            // Scaling compression on the spring coil
            if (springVisual != null)
            {
                Vector3 targetScale = new Vector3(
                    springRestLocalScale.x,
                    springRestLocalScale.y * Mathf.Lerp(1f, 0.35f, ChargeRatio),
                    springRestLocalScale.z
                );
                springVisual.localScale = Vector3.Lerp(springVisual.localScale, targetScale, Time.deltaTime * 22f);
            }
        }

        private void LaunchBall()
        {
            if (ballInLane != null)
            {
                float force = Mathf.Lerp(minLaunchForce, maxLaunchForce, ChargeRatio);
                // Push along local +Z of the inclined table
                Vector3 launchDir = transform.forward;
                ballInLane.AddForce(launchDir * force, ForceMode.Impulse);

                if (PinballAudio.Instance != null) PinballAudio.Instance.PlayLaunch();
                if (PinballGameManager.Instance != null)
                {
                    PinballGameManager.Instance.IsBallInPlay = true;
                    if (PinballGameManager.Instance.hud != null)
                    {
                        PinballGameManager.Instance.hud.ShowBanner("LAUNCH!", new Color(0.3f, 1f, 0.6f));
                    }
                }
            }
        }

        public void SetUILaunchHeld(bool held)
        {
            uiLaunchHeld = held;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Pinball"))
            {
                ballInLane = other.attachedRigidbody;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (ballInLane == null && other.CompareTag("Pinball"))
            {
                ballInLane = other.attachedRigidbody;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Pinball") && other.attachedRigidbody == ballInLane)
            {
                ballInLane = null;
            }
        }
    }
}
