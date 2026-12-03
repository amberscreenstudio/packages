using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Feedback
{
    /// <summary>Wires the demo buttons and the dev HUD. Quiet when the dev console is not installed.</summary>
    public sealed class FeedbackDemo : MonoBehaviour
    {
        public FeedbackPlayer impact;
        public FeedbackPlayer hitStop;
        public FeedbackPlayer slowMotion;
        public FeedbackPlayer punch;
        public FeedbackPlayer squash;
        public FeedbackPlayer textPop;
        public FeedbackPlayer flash;
        public FeedbackPlayer toolClick;
        public RectTransform buttons;

        static string s_LastPlayer = "none";
        static string s_Intensity = "0";

        void OnEnable()
        {
            Wire("Impact", () => Fire("Impact", impact, 1f));
            Wire("Hit-stop", () => Fire("Hit-stop", hitStop, 1f));
            Wire("Slow motion", () => Fire("Slow motion", slowMotion, 1f));
            Wire("Punch", () => Fire("Punch", punch, 1f));
            Wire("Squash", () => Fire("Squash", squash, 1f));
            Wire("Text pop", () => Fire("Text pop", textPop, 1f));
            Wire("Flash", () => Fire("Flash", flash, 1f));
            Wire("Tool click", () => Fire("Tool click", toolClick, 1f));
            Wire("Half impact", () => Fire("Half impact", impact, 0.5f));
            Wire("Reduce shake", ToggleShake);
            Wire("Reduce flashes", ToggleFlashes);
            RefreshReduceLabels();

            var hud = FeedbackHooks.HudSet;
            if (hud == null)
                return;
            hud("Feedback", "Player", () => s_LastPlayer, 0);
            hud("Feedback", "Intensity", () => s_Intensity, 1);
            hud("Feedback", "Clock factor", () => FeedbackTime.Clock.FeedbackFactor.ToString("0.00"), 2);
            hud("Feedback", "Rumble motors", () =>
                FeedbackAccess.LastRumbleLow.ToString("0.00") + " / " + FeedbackAccess.LastRumbleHigh.ToString("0.00"), 3);
            hud("Feedback", "Paused", () => FeedbackTime.Clock.IsPaused ? "yes" : "no", 4);
            hud("Feedback", "Reduce", () =>
            {
                if (!FeedbackAccess.ReduceScreenShake && !FeedbackAccess.ReduceFlashes)
                    return "off";
                if (FeedbackAccess.ReduceScreenShake && FeedbackAccess.ReduceFlashes)
                    return "shake, flashes";
                return FeedbackAccess.ReduceScreenShake ? "shake" : "flashes";
            }, 5);
        }

        void OnDisable()
        {
            FeedbackHooks.HudClear?.Invoke("Feedback");
        }

        void Update()
        {
            var pressed = FeedbackHooks.WasPressed;
            if (pressed == null)
                return;
            if (pressed("1")) Fire("Impact", impact, 1f);
            else if (pressed("2")) Fire("Hit-stop", hitStop, 1f);
            else if (pressed("3")) Fire("Slow motion", slowMotion, 1f);
            else if (pressed("4")) Fire("Punch", punch, 1f);
            else if (pressed("5")) Fire("Squash", squash, 1f);
            else if (pressed("6")) Fire("Text pop", textPop, 1f);
            else if (pressed("7")) Fire("Flash", flash, 1f);
            else if (pressed("8")) Fire("Tool click", toolClick, 1f);
            else if (pressed("9")) Fire("Half impact", impact, 0.5f);
            else if (pressed("0")) ToggleShake();
            else if (pressed("-")) ToggleFlashes();
        }

        static void Fire(string name, FeedbackPlayer player, float intensity)
        {
            s_LastPlayer = name;
            s_Intensity = intensity.ToString("0.00");
            if (player != null)
                player.Play(intensity);
        }

        void ToggleShake()
        {
            FeedbackAccess.ReduceScreenShake = !FeedbackAccess.ReduceScreenShake;
            RefreshReduceLabels();
        }

        void ToggleFlashes()
        {
            FeedbackAccess.ReduceFlashes = !FeedbackAccess.ReduceFlashes;
            RefreshReduceLabels();
        }

        void RefreshReduceLabels()
        {
            SetCaption("Reduce shake", FeedbackAccess.ReduceScreenShake ? "Reduce shake: on" : "Reduce shake");
            SetCaption("Reduce flashes", FeedbackAccess.ReduceFlashes ? "Reduce flashes: on" : "Reduce flashes");
        }

        void Wire(string name, UnityEngine.Events.UnityAction action)
        {
            var button = FindButton(name);
            if (button == null)
                return;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }

        void SetCaption(string name, string caption)
        {
            var button = FindButton(name);
            if (button == null)
                return;
            var text = button.GetComponentInChildren<Text>();
            if (text != null)
                text.text = caption;
        }

        Button FindButton(string name)
        {
            if (buttons == null)
                return null;
            for (int i = 0; i < buttons.childCount; i++)
            {
                var child = buttons.GetChild(i);
                if (child.name == name)
                    return child.GetComponent<Button>();
            }

            return null;
        }
    }
}
