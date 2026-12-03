using UnityEngine;
using UnityEngine.InputSystem;

namespace AmberScreen.Feedback
{
    static class FeedbackInputBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.SetMotors = SetMotors;
            FeedbackHooks.WasPressed = WasPressed;
        }

        static void SetMotors(float low, float high)
        {
            var pads = Gamepad.all;
            for (int i = 0; i < pads.Count; i++)
                pads[i].SetMotorSpeeds(low, high);
        }

        static bool WasPressed(string name)
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || string.IsNullOrEmpty(name))
                return false;
            Key key;
            switch (name)
            {
                case "1": key = Key.Digit1; break;
                case "2": key = Key.Digit2; break;
                case "3": key = Key.Digit3; break;
                case "4": key = Key.Digit4; break;
                case "5": key = Key.Digit5; break;
                case "6": key = Key.Digit6; break;
                case "7": key = Key.Digit7; break;
                case "8": key = Key.Digit8; break;
                case "9": key = Key.Digit9; break;
                case "0": key = Key.Digit0; break;
                case "-": key = Key.Minus; break;
                default: return false;
            }

            var control = keyboard[key];
            return control != null && control.wasPressedThisFrame;
        }
    }
}
