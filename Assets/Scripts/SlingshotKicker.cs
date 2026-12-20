using System.Collections;
using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Angled slingshot kicker above the flippers with anti-stick rebound safeguard.
    /// </summary>
    public class SlingshotKicker : MonoBehaviour
    {
        public float kickSpeed = 14.5f;
        public int scoreValue = 75;
        public Renderer stripRenderer;
        public Color flashColor = new Color(1f, 0.25f, 0.7f);

        private Vector3 initialScale;
        private Coroutine flashRoutine;
        private float lastKickTime = -1f;

        private void Awake()
        {
            initialScale = transform.localScale;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.CompareTag("Pinball")) return;
            KickBall(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!collision.collider.CompareTag("Pinball")) return;
            if (Time.time - lastKickTime > 0.15f)
            {
                KickBall(collision);
            }
        }

        private void KickBall(Collision collision)
        {
            lastKickTime = Time.time;

            Rigidbody rb = collision.rigidbody;
            if (rb != null && collision.contactCount > 0)
            {
                Vector3 kickDir = -collision.GetContact(0).normal;
                kickDir = Vector3.ProjectOnPlane(kickDir, transform.up).normalized;
                if (kickDir.sqrMagnitude < 0.001f) kickDir = transform.right;

                rb.linearVelocity = kickDir * kickSpeed;
            }

            if (PinballAudio.Instance != null) PinballAudio.Instance.PlaySlingshot();
            if (PinballGameManager.Instance != null) PinballGameManager.Instance.AddScore(scoreValue, "SLINGSHOT!");

            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(KickVisual());
        }

        private IEnumerator KickVisual()
        {
            transform.localScale = initialScale * 1.12f;
            if (stripRenderer != null && stripRenderer.material.HasProperty("_EmissionColor"))
            {
                stripRenderer.material.SetColor("_EmissionColor", flashColor * 3.0f);
            }
            yield return new WaitForSeconds(0.1f);
            transform.localScale = initialScale;
            if (stripRenderer != null && stripRenderer.material.HasProperty("_EmissionColor"))
            {
                stripRenderer.material.SetColor("_EmissionColor", flashColor * 1.0f);
            }
        }
    }
}
