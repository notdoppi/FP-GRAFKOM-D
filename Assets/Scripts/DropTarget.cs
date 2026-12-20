using System.Collections;
using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Drop Target demonstrating Translation transformation (drops down into playfield on hit,
    /// rises smoothly back up when target bank resets).
    /// </summary>
    public class DropTarget : MonoBehaviour
    {
        public int scoreValue = 150;
        public float dropDepth = 0.55f;
        public float moveSpeed = 10f;
        public Collider targetCollider;
        public Renderer targetRenderer;
        public Color activeEmission = new Color(0.25f, 1f, 0.35f);

        public bool IsDown { get; private set; }

        private Vector3 upLocalPos;
        private Vector3 downLocalPos;
        private Coroutine moveRoutine;

        private void Awake()
        {
            upLocalPos = transform.localPosition;
            downLocalPos = upLocalPos - new Vector3(0f, dropDepth, 0f);
            if (targetCollider == null) targetCollider = GetComponent<Collider>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (IsDown) return;
            if (!collision.collider.CompareTag("Pinball")) return;

            IsDown = true;
            if (targetCollider != null) targetCollider.enabled = false;

            if (PinballAudio.Instance != null) PinballAudio.Instance.PlayTarget();
            if (PinballGameManager.Instance != null)
            {
                PinballGameManager.Instance.AddScore(scoreValue, "DROP TARGET!");
                PinballGameManager.Instance.OnDropTargetHit();
            }

            SetEmission(0.15f);
            AnimateTo(downLocalPos);
        }

        public void ResetTarget()
        {
            IsDown = false;
            if (targetCollider != null) targetCollider.enabled = true;
            SetEmission(1.2f);
            AnimateTo(upLocalPos);
        }

        private void AnimateTo(Vector3 targetPos)
        {
            if (moveRoutine != null) StopCoroutine(moveRoutine);
            moveRoutine = StartCoroutine(SlideRoutine(targetPos));
        }

        private IEnumerator SlideRoutine(Vector3 targetPos)
        {
            while ((transform.localPosition - targetPos).sqrMagnitude > 0.0004f)
            {
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }
            transform.localPosition = targetPos;
        }

        private void SetEmission(float intensity)
        {
            if (targetRenderer != null && targetRenderer.material.HasProperty("_EmissionColor"))
            {
                targetRenderer.material.SetColor("_EmissionColor", activeEmission * intensity);
            }
        }
    }
}
