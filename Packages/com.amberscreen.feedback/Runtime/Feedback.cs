using System;
using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// One effect on a <see cref="FeedbackPlayer"/>. Concrete types are stored with SerializeReference.
    /// </summary>
    [Serializable]
    public abstract class Feedback
    {
        public bool enabled = true;
        public string label = "";
        public float initialDelay;
        public float duration = 0.25f;
        public float cooldown;
        [Range(0f, 100f)] public float chance = 100f;
        public float intensity = 1f;

        [Tooltip("Can start and keep ticking while the game is paused.")]
        public bool unscaled;

        float m_NextAllowed;
        float m_DelayLeft;
        float m_Scale;
        float m_Duration;
        bool m_Waiting;
        bool m_Active;
        bool m_Began;

        internal bool IsActive => m_Active;
        protected float Scale => m_Scale;
        protected float Duration => m_Duration;
        protected FeedbackPlayer Owner { get; private set; }

        internal bool TryStart(FeedbackPlayer owner, float playerIntensity, float callIntensity, float durationMul, float now)
        {
            if (!enabled)
                return false;
            if (now < m_NextAllowed)
                return false;

            float scale = playerIntensity * callIntensity * intensity;
            if (scale <= 0.0001f)
                return false;
            if (chance < 100f && FeedbackAccess.Random01() * 100f >= chance)
                return false;

            Owner = owner;
            m_Scale = scale;
            float mul = durationMul < 0f ? 0f : durationMul;
            m_Duration = duration * mul;
            m_DelayLeft = initialDelay * mul;
            m_Waiting = m_DelayLeft > 0f;
            m_Active = true;
            m_Began = false;
            if (cooldown > 0f)
                m_NextAllowed = now + cooldown;
            if (!m_Waiting)
                Begin();
            return true;
        }

        /// <summary>Returns true while this effect still needs ticks.</summary>
        internal bool Tick(float scaledDt, float unscaledDt, bool paused)
        {
            if (!m_Active)
                return false;
            if (paused && !unscaled)
                return true;

            float dt = unscaled ? unscaledDt : scaledDt;
            if (m_Waiting)
            {
                m_DelayLeft -= dt;
                if (m_DelayLeft > 0f)
                    return true;
                m_Waiting = false;
                Begin();
            }

            if (OnTick(scaledDt, unscaledDt, m_Scale))
                return true;

            m_Active = false;
            End();
            return false;
        }

        internal void ForceStop()
        {
            m_Active = false;
            m_Waiting = false;
            End();
        }

        void Begin()
        {
            m_Began = true;
            OnPlay(m_Scale, m_Duration);
        }

        void End()
        {
            if (!m_Began)
                return;
            m_Began = false;
            OnStop();
        }

        protected abstract void OnPlay(float scale, float effectDuration);
        protected abstract bool OnTick(float scaledDt, float unscaledDt, float scale);
        protected virtual void OnStop() { }
    }
}
