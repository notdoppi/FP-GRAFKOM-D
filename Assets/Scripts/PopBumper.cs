using System.Collections;
using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// 3D Pop Bumper with energetic radial rebound ("mantul-mantul"),
    /// Scaling punch animation, emissive material pulse, and dynamic Point Light flash.
    /// </summary>
    public class PopBumper : MonoBehaviour
    {
        [Header("Bumper Settings")]
        public float bounceSpeed = 17.5f;
        public float maxBounceSpeed = 23f;
        public int scoreValue = 100;
        public float punchScaleMultiplier = 1.28f;
        public float punchDuration = 0.16f;

        [Header("Lighting & Visuals")]
        public Light bumperLight;
        public Renderer glowRenderer;
        public Color baseEmissionColor = Color.cyan;
        public float restLightIntensity = 4.5f;
        public float hitLightIntensity = 14.0f;

        private Vector3 initialScale;
        private Coroutine animRoutine;
        private float lastHitTime = -1f;

        private void Awake()
        {
            initialScale = transform.localScale;
            if (bumperLight != null)
            {
                bumperLight.intensity = restLightIntensity;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.CompareTag("Pinball")) return;
            BounceBall(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!collision.collider.CompareTag("Pinball")) return;
            // Prevent ball from ever resting against a bumper
            if (Time.time - lastHitTime > 0.12f)
            {
                BounceBall(collision);
            }
        }

        private void BounceBall(Collision collision)
        {
            lastHitTime = Time.time;

            Rigidbody rb = collision.rigidbody;
            if (rb != null)
            {
                // Radial outward direction along the inclined playfield plane
                Vector3 radialDir = collision.transform.position - transform.position;
                radialDir = Vector3.ProjectOnPlane(radialDir, transform.up).normalized;
                if (radialDir.sqrMagnitude < 0.001f) radialDir = -transform.forward;

                // Add slight random angle variation so consecutive hits chain excitingly between the 3 bumpers
                float jitterAngle = Random.Range(-10f, 10f);
                radialDir = Quaternion.AngleAxis(jitterAngle, transform.up) * radialDir;

                // Guarantee energetic outgoing rebound velocity
                float incomingSpeed = Vector3.ProjectOnPlane(rb.linearVelocity, transform.up).magnitude;
                float targetSpeed = Mathf.Clamp(Mathf.Max(bounceSpeed, incomingSpeed * 1.15f), bounceSpeed, maxBounceSpeed);
                rb.linearVelocity = radialDir * targetSpeed;
            }

            if (PinballAudio.Instance != null) PinballAudio.Instance.PlayBumper();
            if (PinballGameManager.Instance != null) PinballGameManager.Instance.AddScore(scoreValue, "POP BUMPER!");

            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(PunchAnimation());
        }

        private IEnumerator PunchAnimation()
        {
            if (bumperLight != null) bumperLight.intensity = hitLightIntensity;
            SetEmission(3.4f);

            float half = punchDuration * 0.35f;
            float elapsed = 0f;

            // Scale up punch
            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / half;
                transform.localScale = Vector3.Lerp(initialScale, initialScale * punchScaleMultiplier, t);
                yield return null;
            }

            // Scale back down smoothly
            elapsed = 0f;
            float back = punchDuration * 0.65f;
            while (elapsed < back)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / back;
                transform.localScale = Vector3.Lerp(initialScale * punchScaleMultiplier, initialScale, t);
                if (bumperLight != null)
                {
                    bumperLight.intensity = Mathf.Lerp(hitLightIntensity, restLightIntensity, t);
                }
                SetEmission(Mathf.Lerp(3.4f, 1.0f, t));
                yield return null;
            }

            transform.localScale = initialScale;
            if (bumperLight != null) bumperLight.intensity = restLightIntensity;
            SetEmission(1.0f);
        }

        private void SetEmission(float intensity)
        {
            if (glowRenderer == null) return;
            Material mat = glowRenderer.material;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", baseEmissionColor * intensity);
            }
        }
    }
}
