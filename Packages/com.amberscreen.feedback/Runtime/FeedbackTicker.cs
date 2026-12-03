using System.Collections.Generic;
using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Ticks only players that are currently playing. The runner component disables itself when idle.
    /// </summary>
    static class FeedbackTicker
    {
        static readonly List<FeedbackPlayer> s_Active = new List<FeedbackPlayer>(4);
        static FeedbackTickerBehaviour s_Runner;

        public static void Watch(FeedbackPlayer player)
        {
            if (player == null || player.Watched)
                return;
            player.Watched = true;
            s_Active.Add(player);
            EnsureRunning();
        }

        public static void Release(FeedbackPlayer player)
        {
            if (player == null || !player.Watched)
                return;
            player.Watched = false;
            s_Active.Remove(player);
            if (s_Active.Count == 0 && s_Runner != null)
                s_Runner.enabled = false;
        }

        public static void Tick(float scaledDt, float unscaledDt)
        {
            FeedbackTime.Clock.Apply();
            for (int i = s_Active.Count - 1; i >= 0; i--)
            {
                var player = s_Active[i];
                if (player == null)
                {
                    s_Active.RemoveAt(i);
                    continue;
                }

                if (!player.TickActive(scaledDt, unscaledDt))
                {
                    player.Watched = false;
                    s_Active.RemoveAt(i);
                }
            }

            FeedbackTime.Clock.Apply();
            if (s_Active.Count == 0 && s_Runner != null)
                s_Runner.enabled = false;
        }

        internal static void ResetForTests()
        {
            for (int i = 0; i < s_Active.Count; i++)
            {
                if (s_Active[i] != null)
                    s_Active[i].Watched = false;
            }

            s_Active.Clear();
            if (s_Runner != null)
                s_Runner.enabled = false;
        }

        static void EnsureRunning()
        {
            if (!Application.isPlaying)
                return;
            if (s_Runner == null)
            {
                var go = new GameObject("[AmberScreen Feedback]")
                {
                    hideFlags = HideFlags.HideAndDontSave
                };
                Object.DontDestroyOnLoad(go);
                s_Runner = go.AddComponent<FeedbackTickerBehaviour>();
            }

            s_Runner.enabled = true;
        }

        sealed class FeedbackTickerBehaviour : MonoBehaviour
        {
            void Update()
            {
                Tick(Time.deltaTime, Time.unscaledDeltaTime);
            }
        }
    }
}
