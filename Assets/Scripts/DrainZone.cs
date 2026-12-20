using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Detects when the pinball falls past the flippers into the drain zone.
    /// </summary>
    public class DrainZone : MonoBehaviour
    {
        private float lastDrainTime = -5f;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Pinball")) return;
            if (Time.time - lastDrainTime < 0.8f) return;

            lastDrainTime = Time.time;
            if (PinballGameManager.Instance != null)
            {
                PinballGameManager.Instance.OnBallDrained();
            }
        }
    }
}
