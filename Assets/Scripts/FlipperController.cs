using UnityEngine;
using UnityEngine.EventSystems;

namespace Pinball3D
{
    /// <summary>
    /// Controls a 3D pinball flipper using HingeJoint spring rotation.
    /// Supports both Keyboard and Mouse input (multi-modal user interaction).
    /// </summary>
    [RequireComponent(typeof(HingeJoint))]
    public class FlipperController : MonoBehaviour
    {
        public enum FlipperSide { Left, Right }

        [Header("Flipper Configuration")]
        public FlipperSide side = FlipperSide.Left;
        public float restAngle = 0f;
        public float pressedAngle = -52f;
        public float hitStrength = 14000f;
        public float flipperDamper = 180f;

        private HingeJoint hinge;
        private bool uiButtonPressed;
        private bool wasPressed;

        private void Awake()
        {
            hinge = GetComponent<HingeJoint>();
            hinge.useSpring = true;
            hinge.useLimits = true;

            JointLimits limits = hinge.limits;
            limits.min = Mathf.Min(restAngle, pressedAngle);
            limits.max = Mathf.Max(restAngle, pressedAngle);
            hinge.limits = limits;
        }

        private void Update()
        {
            bool pressed = IsKeyboardPressed() || IsMousePlayfieldPressed() || uiButtonPressed;

            JointSpring spring = hinge.spring;
            spring.spring = hitStrength;
            spring.damper = flipperDamper;
            spring.targetPosition = pressed ? pressedAngle : restAngle;
            hinge.spring = spring;

            if (pressed && !wasPressed)
            {
                if (PinballAudio.Instance != null) PinballAudio.Instance.PlayFlipper();
            }

            wasPressed = pressed;
        }

        private bool IsKeyboardPressed()
        {
            if (side == FlipperSide.Left)
            {
                return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Z);
            }
            return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.Slash);
        }

        private bool IsMousePlayfieldPressed()
        {
            if (!Input.GetMouseButton(0)) return false;

            // Ignore clicks over UI buttons/panels
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return false;
            }

            bool isLeftHalf = Input.mousePosition.x < Screen.width * 0.5f;
            return (side == FlipperSide.Left && isLeftHalf) || (side == FlipperSide.Right && !isLeftHalf);
        }

        public void SetUIPressed(bool isPressed)
        {
            uiButtonPressed = isPressed;
        }
    }
}
