using UnityEngine;
using UnityEngine.InputSystem;

namespace ShieldBash
{
    public static class ShieldBashInput
    {
        public static AbilityIntent ReadHuman(int humanIndex)
        {
            return humanIndex == 0 ? ReadKeyboard() : ReadGamepad(humanIndex - 1);
        }

        private static AbilityIntent ReadKeyboard()
        {
            AbilityIntent intent = new AbilityIntent();
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return intent;
            }

            Vector2 move = Vector2.zero;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;

            intent.Move = Vector2.ClampMagnitude(move, 1f);
            intent.Bash = keyboard.spaceKey.wasPressedThisFrame;
            intent.Guard = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            intent.Dash = keyboard.eKey.wasPressedThisFrame;
            intent.ThrowShield = keyboard.qKey.wasPressedThisFrame;
            intent.RecallShield = keyboard.rKey.wasPressedThisFrame;
            intent.Shockwave = keyboard.fKey.wasPressedThisFrame;
            return intent;
        }

        private static AbilityIntent ReadGamepad(int gamepadIndex)
        {
            AbilityIntent intent = new AbilityIntent();
            if (gamepadIndex < 0 || gamepadIndex >= Gamepad.all.Count)
            {
                return intent;
            }

            Gamepad gamepad = Gamepad.all[gamepadIndex];
            Vector2 stick = gamepad.leftStick.ReadValue();
            Vector2 dpad = gamepad.dpad.ReadValue();
            intent.Move = stick.sqrMagnitude > 0.12f ? Vector2.ClampMagnitude(stick, 1f) : dpad;
            intent.Bash = gamepad.buttonSouth.wasPressedThisFrame;
            intent.Guard = gamepad.buttonEast.isPressed;
            intent.Dash = gamepad.buttonWest.wasPressedThisFrame;
            intent.ThrowShield = gamepad.buttonNorth.wasPressedThisFrame;
            intent.RecallShield = gamepad.leftShoulder.wasPressedThisFrame;
            intent.Shockwave = gamepad.rightShoulder.wasPressedThisFrame || gamepad.rightTrigger.wasPressedThisFrame;
            return intent;
        }
    }
}

