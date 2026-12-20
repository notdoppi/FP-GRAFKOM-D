using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Pinball3D
{
    /// <summary>
    /// Informative HUD & Help/Guide overlay (Petunjuk Penggunaan).
    /// Displays Score, High Score, Multiplier, Balls Left, Plunger Power Bar,
    /// Camera Mode, Lighting Mode, Audio toggle, and interactive Mouse buttons.
    /// </summary>
    public class PinballHUD : MonoBehaviour
    {
        [Header("HUD Text Elements")]
        public Text scoreText;
        public Text highScoreText;
        public Text multiplierText;
        public Text ballsText;
        public Text cameraModeText;
        public Text bannerText;

        [Header("Power Meter")]
        public Image plungerFillImage;

        [Header("Panels")]
        public GameObject helpPanel;
        public GameObject gameOverPanel;
        public Text gameOverScoreText;

        [Header("Interactive Buttons")]
        public Button cameraButton;
        public Button helpButton;
        public Button closeHelpButton;
        public Button lightingButton;
        public Button muteButton;
        public Button restartButton;
        public Button gameOverRestartButton;
        public Text muteButtonText;
        public Text lightingButtonText;

        [Header("Hold Controls (Mouse Play)")]
        public HoldButtonTrigger leftFlipperHold;
        public HoldButtonTrigger rightFlipperHold;
        public HoldButtonTrigger launchHold;

        [Header("Scene Links")]
        public FlipperController leftFlipper;
        public FlipperController rightFlipper;
        public PlungerController plunger;
        public LightingController lightingController;

        private Coroutine bannerRoutine;

        private void Start()
        {
            if (cameraButton != null)
            {
                cameraButton.onClick.AddListener(() =>
                {
                    if (PinballGameManager.Instance != null && PinballGameManager.Instance.cameraRig != null)
                        PinballGameManager.Instance.cameraRig.CycleCameraMode();
                });
            }

            if (helpButton != null) helpButton.onClick.AddListener(ToggleHelp);
            if (closeHelpButton != null) closeHelpButton.onClick.AddListener(() => SetHelpVisible(false));

            if (lightingButton != null)
            {
                lightingButton.onClick.AddListener(() =>
                {
                    if (lightingController != null) lightingController.ToggleLightingMode();
                });
            }

            if (muteButton != null)
            {
                muteButton.onClick.AddListener(() =>
                {
                    if (PinballAudio.Instance != null)
                    {
                        PinballAudio.Instance.ToggleMute();
                        UpdateHUD();
                    }
                });
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() =>
                {
                    if (PinballGameManager.Instance != null) PinballGameManager.Instance.StartNewGame();
                });
            }

            if (gameOverRestartButton != null)
            {
                gameOverRestartButton.onClick.AddListener(() =>
                {
                    if (PinballGameManager.Instance != null) PinballGameManager.Instance.StartNewGame();
                });
            }

            if (leftFlipperHold != null && leftFlipper != null)
            {
                leftFlipperHold.OnHoldChanged = pressed => leftFlipper.SetUIPressed(pressed);
            }

            if (rightFlipperHold != null && rightFlipper != null)
            {
                rightFlipperHold.OnHoldChanged = pressed => rightFlipper.SetUIPressed(pressed);
            }

            if (launchHold != null && plunger != null)
            {
                launchHold.OnHoldChanged = held => plunger.SetUILaunchHeld(held);
            }

            // Show help panel initially? Let's keep it closed at launch so player sees the 3D table immediately,
            // with a clear "? Bantuan (H)" button right in the top bar.
            SetHelpVisible(false);
            SetGameOverVisible(false);
            UpdateHUD();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.F1))
            {
                ToggleHelp();
            }

            if (plungerFillImage != null && plunger != null)
            {
                plungerFillImage.fillAmount = plunger.ChargeRatio;
                plungerFillImage.color = Color.Lerp(new Color(0.2f, 0.9f, 0.4f), new Color(1f, 0.25f, 0.2f), plunger.ChargeRatio);
            }
        }

        public void UpdateHUD()
        {
            var gm = PinballGameManager.Instance;
            if (gm == null) return;

            if (scoreText != null) scoreText.text = $"SKOR: {gm.Score:N0}";
            if (highScoreText != null) highScoreText.text = $"TERTINGGI: {gm.HighScore:N0}";
            if (multiplierText != null) multiplierText.text = $"MULTIPLIER: x{gm.Multiplier}";

            if (ballsText != null)
            {
                string dots = "";
                for (int i = 0; i < gm.startingBalls; i++)
                {
                    dots += (i < gm.BallsRemaining) ? "● " : "○ ";
                }
                ballsText.text = $"BOLA: {dots.Trim()}";
            }

            if (cameraModeText != null && gm.cameraRig != null)
            {
                cameraModeText.text = $"Kamera [C]: {gm.cameraRig.CurrentModeLabel}";
            }

            if (muteButtonText != null && PinballAudio.Instance != null)
            {
                muteButtonText.text = PinballAudio.Instance.IsMuted ? "Audio: OFF" : "Audio: ON";
            }

            if (lightingButtonText != null && lightingController != null)
            {
                lightingButtonText.text = lightingController.IsNeonNightMode ? "Lampu [L]: Neon" : "Lampu [L]: Terang";
            }

            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = $"Skor Akhir: {gm.Score:N0}\nSkor Tertinggi: {gm.HighScore:N0}";
            }
        }

        public void ToggleHelp()
        {
            if (helpPanel == null) return;
            SetHelpVisible(!helpPanel.activeSelf);
        }

        public void SetHelpVisible(bool visible)
        {
            if (helpPanel != null) helpPanel.SetActive(visible);
        }

        public void SetGameOverVisible(bool visible)
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(visible);
        }

        public void ShowBanner(string message, Color color)
        {
            if (bannerText == null) return;
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine(message, color));
        }

        private IEnumerator BannerRoutine(string message, Color color)
        {
            bannerText.text = message;
            bannerText.color = color;
            bannerText.gameObject.SetActive(true);
            yield return new WaitForSeconds(2.1f);
            bannerText.gameObject.SetActive(false);
        }
    }
}
