using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// 3D Spinner Gate demonstrating continuous Rotation transformation.
    /// Accelerates rapidly when the ball passes through, scoring points per revolution.
    /// </summary>
    public class SpinnerGate : MonoBehaviour
    {
        public Transform spinnerBlade;
        public float idleSpinSpeed = 45f;
        public float maxSpinSpeed = 1400f;
        public float spinDecay = 320f;
        public int pointsPerSpin = 50;

        private float currentSpinSpeed;
        private float accumulatedAngle;

        private void Start()
        {
            currentSpinSpeed = idleSpinSpeed;
        }

        private void Update()
        {
            if (spinnerBlade == null) return;

            float deltaAngle = currentSpinSpeed * Time.deltaTime;
            spinnerBlade.Rotate(Vector3.right, deltaAngle, Space.Self);

            if (currentSpinSpeed > idleSpinSpeed + 20f)
            {
                accumulatedAngle += deltaAngle;
                if (accumulatedAngle >= 360f)
                {
                    accumulatedAngle -= 360f;
                    if (PinballAudio.Instance != null) PinballAudio.Instance.PlaySpinner();
                    if (PinballGameManager.Instance != null)
                    {
                        PinballGameManager.Instance.AddScore(pointsPerSpin);
                    }
                }
                currentSpinSpeed = Mathf.MoveTowards(currentSpinSpeed, idleSpinSpeed, spinDecay * Time.deltaTime);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Pinball")) return;

            float speed = other.attachedRigidbody != null ? other.attachedRigidbody.linearVelocity.magnitude : 10f;
            currentSpinSpeed = Mathf.Clamp(speed * 95f, 550f, maxSpinSpeed);

            if (PinballAudio.Instance != null) PinballAudio.Instance.PlaySpinner();
            if (PinballGameManager.Instance != null)
            {
                PinballGameManager.Instance.AddScore(pointsPerSpin, "SPINNER GATE!");
            }
        }
    }
}
