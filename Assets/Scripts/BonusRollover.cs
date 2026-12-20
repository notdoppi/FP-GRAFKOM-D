using System.Collections;
using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Rollover sensor beneath the animated floating 3D Star Mascot.
    /// </summary>
    public class BonusRollover : MonoBehaviour
    {
        public int scoreValue = 250;
        public Light starLight;
        public float cooldown = 0.6f;

        private float lastHitTime = -10f;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Pinball")) return;
            if (Time.time - lastHitTime < cooldown) return;

            lastHitTime = Time.time;
            if (PinballAudio.Instance != null) PinballAudio.Instance.PlayBonusChime();
            if (PinballGameManager.Instance != null)
            {
                PinballGameManager.Instance.AddScore(scoreValue, "STAR BONUS!");
            }

            if (starLight != null) StartCoroutine(FlashLight());
        }

        private IEnumerator FlashLight()
        {
            float baseIntensity = starLight.intensity;
            starLight.intensity = baseIntensity * 3.5f;
            yield return new WaitForSeconds(0.25f);
            starLight.intensity = baseIntensity;
        }
    }
}
