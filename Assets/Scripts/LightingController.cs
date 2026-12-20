using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Manages the scene's 3 lighting types (Directional, Spot, Point) and lets the user
    /// toggle between Neon Arcade mode and Bright Studio mode (press L or UI button).
    /// </summary>
    public class LightingController : MonoBehaviour
    {
        public Light directionalKeyLight;
        public Light[] spotLights;
        public Light[] pointLights;

        public bool IsNeonNightMode { get; private set; } = true;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                ToggleLightingMode();
            }
        }

        public void ToggleLightingMode()
        {
            IsNeonNightMode = !IsNeonNightMode;
            ApplyLightingMode();

            if (PinballGameManager.Instance != null && PinballGameManager.Instance.hud != null)
            {
                string mode = IsNeonNightMode ? "NEON ARCADE (DARK)" : "STUDIO TERANG";
                PinballGameManager.Instance.hud.ShowBanner($"PENCAHAYAAN: {mode}", new Color(1f, 0.85f, 0.4f));
                PinballGameManager.Instance.hud.UpdateHUD();
            }
        }

        public void ApplyLightingMode()
        {
            if (directionalKeyLight != null)
            {
                directionalKeyLight.intensity = IsNeonNightMode ? 0.65f : 1.35f;
                directionalKeyLight.color = IsNeonNightMode
                    ? new Color(0.75f, 0.82f, 1f)
                    : new Color(1f, 0.97f, 0.92f);
            }

            if (spotLights != null)
            {
                foreach (var spot in spotLights)
                {
                    if (spot != null) spot.intensity = IsNeonNightMode ? 18f : 10f;
                }
            }

            RenderSettings.ambientLight = IsNeonNightMode
                ? new Color(0.11f, 0.13f, 0.2f)
                : new Color(0.32f, 0.34f, 0.38f);
        }
    }
}
