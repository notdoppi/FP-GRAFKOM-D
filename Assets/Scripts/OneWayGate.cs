using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// One-way gate at the top of the plunger lane: allows ball to exit upward
    /// into the playfield, then blocks it from re-entering the plunger lane.
    /// </summary>
    public class OneWayGate : MonoBehaviour
    {
        public Collider solidBlocker;
        public Transform gateVisual;

        private bool ballPassingUp;

        private void Start()
        {
            if (solidBlocker != null) solidBlocker.enabled = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Pinball")) return;
            Rigidbody rb = other.attachedRigidbody;
            if (rb == null) return;

            // Check if ball is moving along +Z (upward out of plunger lane)
            float forwardVel = Vector3.Dot(rb.linearVelocity, transform.forward);
            if (forwardVel > 0.2f)
            {
                ballPassingUp = true;
                if (solidBlocker != null) solidBlocker.enabled = false;
                if (gateVisual != null) gateVisual.localRotation = Quaternion.Euler(0f, -55f, 0f);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Pinball")) return;
            if (ballPassingUp)
            {
                ballPassingUp = false;
                if (solidBlocker != null) solidBlocker.enabled = true;
                if (gateVisual != null) gateVisual.localRotation = Quaternion.identity;
            }
        }
    }
}
