using System.Collections;
using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Central game manager controlling score, multiplier, ball lifecycle,
    /// drop-target bank bonuses, and physics configuration.
    /// </summary>
    public class PinballGameManager : MonoBehaviour
    {
        public static PinballGameManager Instance { get; private set; }

        [Header("Game Rules")]
        public int startingBalls = 3;
        public float tableGravity = -18f;

        [Header("Scene References")]
        public Rigidbody ballRigidbody;
        public Transform ballSpawnPoint;
        public PlungerController plunger;
        public DropTarget[] dropTargets;
        public PinballHUD hud;
        public CameraRigController cameraRig;

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int BallsRemaining { get; private set; }
        public int Multiplier { get; private set; } = 1;
        public bool IsGameOver { get; private set; }
        public bool IsBallInPlay { get; set; }

        private const string HighScoreKey = "Pinball3D_HighScore";
        private Vector3 ballInitialScale = Vector3.one;
        private Vector3 lastCheckedBallPos;
        private float stuckTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Physics.gravity = new Vector3(0f, tableGravity, 0f);
            Time.fixedDeltaTime = 0.01f;

            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        private void Start()
        {
            if (ballRigidbody != null)
            {
                ballInitialScale = ballRigidbody.transform.localScale;
            }
            StartNewGame();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                if (IsGameOver || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    StartNewGame();
                }
            }

            // Anti-stuck safeguard: detect if ball barely moves (even if jittering in a corner)
            // anywhere outside the plunger lane, and immediately kick it back into active play.
            if (!IsGameOver && ballRigidbody != null && !ballRigidbody.isKinematic)
            {
                bool inPlungerLane = ballRigidbody.transform.localPosition.x > 3.75f && ballRigidbody.transform.localPosition.z < 4.5f;
                if (!inPlungerLane)
                {
                    float movedDist = Vector3.Distance(ballRigidbody.position, lastCheckedBallPos);
                    if (movedDist < 0.25f)
                    {
                        stuckTimer += Time.deltaTime;
                        if (stuckTimer > 1.1f)
                        {
                            // Push toward playfield center & slightly up/down to break free cleanly
                            Vector3 localPos = ballRigidbody.transform.localPosition;
                            Vector3 toCenterLocal = new Vector3(-0.6f - localPos.x, 0f, 0.5f - localPos.z).normalized;
                            Vector3 nudgeWorld = ballRigidbody.transform.parent != null
                                ? ballRigidbody.transform.parent.TransformDirection(toCenterLocal)
                                : toCenterLocal;

                            ballRigidbody.linearVelocity = nudgeWorld * 9.5f;
                            stuckTimer = 0f;
                            lastCheckedBallPos = ballRigidbody.position;
                        }
                    }
                    else
                    {
                        stuckTimer = 0f;
                        lastCheckedBallPos = ballRigidbody.position;
                    }
                }
                else
                {
                    stuckTimer = 0f;
                    lastCheckedBallPos = ballRigidbody.position;
                }
            }
        }

        public void StartNewGame()
        {
            Score = 0;
            Multiplier = 1;
            BallsRemaining = startingBalls;
            IsGameOver = false;
            IsBallInPlay = false;

            ResetAllDropTargets();
            SpawnBall();

            if (hud != null)
            {
                hud.SetGameOverVisible(false);
                hud.UpdateHUD();
                hud.ShowBanner("SIAP MELUNCUR! TAHAN SPASI / TOMBOL LAUNCH", new Color(0.2f, 0.95f, 1f));
            }
        }

        public void AddScore(int basePoints, string reason = "")
        {
            if (IsGameOver) return;

            int gained = basePoints * Multiplier;
            Score += gained;

            if (Score > HighScore)
            {
                HighScore = Score;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
            }

            if (hud != null)
            {
                hud.UpdateHUD();
                if (!string.IsNullOrEmpty(reason))
                {
                    hud.ShowBanner($"{reason}  +{gained}", new Color(1f, 0.9f, 0.3f));
                }
            }
        }

        public void OnDropTargetHit()
        {
            if (dropTargets == null || dropTargets.Length == 0) return;

            bool allDown = true;
            foreach (var target in dropTargets)
            {
                if (target != null && !target.IsDown)
                {
                    allDown = false;
                    break;
                }
            }

            if (allDown)
            {
                Multiplier = Mathf.Min(Multiplier + 1, 5);
                AddScore(500, $"TARGET BANK CLEAR! MULTIPLIER x{Multiplier}");
                if (PinballAudio.Instance != null) PinballAudio.Instance.PlayBonusChime();
                StartCoroutine(ResetTargetsAfterDelay(1.2f));
            }
        }

        private IEnumerator ResetTargetsAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            ResetAllDropTargets();
        }

        private void ResetAllDropTargets()
        {
            if (dropTargets == null) return;
            foreach (var target in dropTargets)
            {
                if (target != null) target.ResetTarget();
            }
        }

        public void OnBallDrained()
        {
            if (IsGameOver) return;

            IsBallInPlay = false;
            BallsRemaining--;
            Multiplier = 1;

            if (PinballAudio.Instance != null) PinballAudio.Instance.PlayDrain();

            if (BallsRemaining <= 0)
            {
                IsGameOver = true;
                if (ballRigidbody != null)
                {
                    ballRigidbody.linearVelocity = Vector3.zero;
                    ballRigidbody.angularVelocity = Vector3.zero;
                    ballRigidbody.isKinematic = true;
                }

                if (hud != null)
                {
                    hud.UpdateHUD();
                    hud.SetGameOverVisible(true);
                    hud.ShowBanner("GAME OVER! TEKAN R UNTUK MAIN LAGI", new Color(1f, 0.35f, 0.4f));
                }
            }
            else
            {
                if (hud != null)
                {
                    hud.UpdateHUD();
                    hud.ShowBanner($"BOLA JATUH! SISA BOLA: {BallsRemaining}", new Color(1f, 0.55f, 0.25f));
                }
                StartCoroutine(RespawnBallAfterDelay(1.1f));
            }
        }

        private IEnumerator RespawnBallAfterDelay(float delay)
        {
            if (ballRigidbody != null)
            {
                ballRigidbody.isKinematic = true;
            }
            yield return new WaitForSeconds(delay);
            SpawnBall();
        }

        public void SpawnBall()
        {
            if (ballRigidbody == null || ballSpawnPoint == null) return;

            ballRigidbody.isKinematic = false;
            ballRigidbody.linearVelocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
            ballRigidbody.position = ballSpawnPoint.position;
            ballRigidbody.rotation = Quaternion.identity;

            TrailRenderer trail = ballRigidbody.GetComponent<TrailRenderer>();
            if (trail != null) trail.Clear();

            IsBallInPlay = false;
            stuckTimer = 0f;

            StartCoroutine(BallSpawnScaleRoutine());
        }

        private IEnumerator BallSpawnScaleRoutine()
        {
            Transform t = ballRigidbody.transform;
            float elapsed = 0f;
            float duration = 0.25f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0.2f, 1f, elapsed / duration);
                t.localScale = ballInitialScale * k;
                yield return null;
            }
            t.localScale = ballInitialScale;
        }
    }
}
