using System.Collections.Generic;
using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Plays a list of <see cref="Feedback"/> entries. Idle players have no Update.
    /// </summary>
    public sealed class FeedbackPlayer : MonoBehaviour
    {
        [Min(0f)] public float intensity = 1f;
        [Min(0f)] public float initialDelay;
        [Min(0f)] public float cooldown;
        [Range(0f, 100f)] public float chance = 100f;
        [Min(0f)] public float durationMultiplier = 1f;

        [SerializeReference] public List<Feedback> feedbacks = new List<Feedback>();

        float m_NextAllowed;
        float m_DelayLeft;
        float m_Call = 1f;
        bool m_Playing;
        bool m_Started;
        internal bool Watched;

        public bool IsPlaying => m_Playing;

        public void Play() => Play(1f);

        public void Play(float playIntensity)
        {
            if (playIntensity <= 0.0001f || intensity <= 0.0001f)
                return;

            float now = FeedbackAccess.NowUnscaled();
            if (now < m_NextAllowed)
                return;
            if (chance < 100f && FeedbackAccess.Random01() * 100f >= chance)
                return;

            bool paused = FeedbackTime.Clock.IsPaused;
            if (paused && !AnyUnscaled())
                return;

            if (m_Playing)
                Stop();

            if (cooldown > 0f)
                m_NextAllowed = now + cooldown;

            m_Call = playIntensity;
            float mul = durationMultiplier < 0f ? 0f : durationMultiplier;
            m_DelayLeft = initialDelay * mul;
            m_Started = false;
            m_Playing = true;
            FeedbackTicker.Watch(this);
        }

        public void Stop()
        {
            m_Playing = false;
            m_Started = false;
            StopEntries();
            FeedbackTicker.Release(this);
            FeedbackTime.Clock.Apply();
        }

        [ContextMenu("Preview")]
        void Preview()
        {
            if (Application.isPlaying)
                Play();
        }

        void OnDisable()
        {
            if (m_Playing || Watched)
                Stop();
        }

        internal bool TickActive(float scaledDt, float unscaledDt)
        {
            if (!m_Playing)
                return false;

            bool paused = FeedbackTime.Clock.IsPaused;
            if (m_DelayLeft > 0f)
            {
                if (paused && !AnyUnscaled())
                    return true;
                float dt = AnyUnscaled() ? unscaledDt : scaledDt;
                m_DelayLeft -= dt;
                if (m_DelayLeft > 0f)
                    return true;
            }

            if (!m_Started)
            {
                m_Started = true;
                StartEntries();
            }

            bool any = false;
            var list = feedbacks;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var entry = list[i];
                    if (entry != null && entry.Tick(scaledDt, unscaledDt, paused))
                        any = true;
                }
            }

            if (!any)
            {
                m_Playing = false;
                return false;
            }

            return true;
        }

        void StartEntries()
        {
            float now = FeedbackAccess.NowUnscaled();
            float mul = durationMultiplier < 0f ? 0f : durationMultiplier;
            bool paused = FeedbackTime.Clock.IsPaused;
            var list = feedbacks;
            if (list == null)
                return;
            for (int i = 0; i < list.Count; i++)
            {
                var entry = list[i];
                if (entry == null)
                    continue;
                if (paused && !entry.unscaled)
                    continue;
                entry.TryStart(this, intensity, m_Call, mul, now);
            }
        }

        void StopEntries()
        {
            var list = feedbacks;
            if (list == null)
                return;
            for (int i = 0; i < list.Count; i++)
                list[i]?.ForceStop();
        }

        bool AnyUnscaled()
        {
            var list = feedbacks;
            if (list == null)
                return false;
            for (int i = 0; i < list.Count; i++)
            {
                var entry = list[i];
                if (entry != null && entry.enabled && entry.unscaled)
                    return true;
            }

            return false;
        }
    }
}
