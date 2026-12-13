using UnityEngine;
using UnityEngine.InputSystem;
using Nocxur.Sim;

namespace Nocxur.Presentation
{
    // Keyboard for editor testing, floating touch joystick on the left half for
    // devices. Dash and ultimate buttons are UI elements that write into the
    // same flags. Mirrors the web input module.
    public sealed class InputAdapter
    {
        public float StickSize = 1f;
        public bool DashHeld;
        public bool UltimatePressed;
        public bool PausePressed;
        public bool DashAllowed = true;

        private TouchscreenStick stick;

        public InputFrame Poll(float aspectCorrected = 1f)
        {
            float x = 0f, y = 0f;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
                DashHeld = (kb.spaceKey.isPressed || kb.shiftKey.isPressed) || TouchDashHeld;
                if (kb.fKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame) UltimatePressed = true;
                if (kb.escapeKey.wasPressedThisFrame) PausePressed = true;
            }
            if (kb == null) DashHeld = TouchDashHeld;
            if (stick != null && stick.active)
            {
                if (Mathf.Abs(stick.dx) > 0.12f) x = stick.dx;
                if (Mathf.Abs(stick.dy) > 0.12f) y = stick.dy;
            }
            float len = Mathf.Sqrt(x * x + y * y);
            if (len > 1f) { x /= len; y /= len; }
            var frame = new InputFrame { moveX = x, moveY = y, dash = DashHeld, ultimate = UltimatePressed };
            UltimatePressed = false;
            PausePressed = false;
            return frame;
        }

        public bool TouchDashHeld;

        public void SetStick(TouchscreenStick value) { stick = value; }
        public TouchscreenStick GetStick() { return stick; }
    }

    public sealed class TouchscreenStick
    {
        public int fingerId = -1;
        public Vector2 origin;
        public Vector2 current;
        public float dx;
        public float dy;
        public bool active => fingerId >= 0;

        public void UpdateFromTouch(int touchFingerId, Vector2 screenPosition, float maxRadius)
        {
            if (fingerId < 0) { fingerId = touchFingerId; origin = screenPosition; }
            if (touchFingerId != fingerId) return;
            current = screenPosition;
            Vector2 delta = current - origin;
            float dist = delta.magnitude;
            if (dist > maxRadius) delta = delta.normalized * maxRadius;
            float inv = maxRadius > 0f ? 1f / maxRadius : 0f;
            dx = delta.x * inv;
            dy = delta.y * inv;
        }

        public void End(int id)
        {
            if (id == fingerId) { fingerId = -1; dx = 0f; dy = 0f; }
        }
    }
}
