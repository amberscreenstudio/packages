using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Time-scale owner for feedbacks. Factors stack by multiplying.
    /// A game that already owns <c>Time.timeScale</c> replaces <see cref="FeedbackTime.Clock"/>
    /// and applies <c>gameScale * FeedbackFactor</c> itself.
    /// </summary>
    public interface IFeedbackClock
    {
        float GameScale { get; }
        float FeedbackFactor { get; }
        bool IsPaused { get; }
        void SetGameScale(float scale);
        void SetFactor(int id, float factor);
        void ClearFactor(int id);
        void Apply();
    }

    public static class FeedbackTime
    {
        static IFeedbackClock s_Clock;
        static int s_NextId = 1;

        public static IFeedbackClock Clock
        {
            get => s_Clock ?? (s_Clock = new DefaultFeedbackClock());
            set => s_Clock = value;
        }

        internal static int RentId() => s_NextId++;

        internal static void ResetForTests()
        {
            s_NextId = 1;
            s_Clock = new DefaultFeedbackClock();
        }
    }

    /// <summary>
    /// Default clock. Writes <c>Time.timeScale = gameScale * product(factors)</c> and
    /// does not write while paused, so a pause menu that sets timeScale to 0 is left alone.
    /// </summary>
    public sealed class DefaultFeedbackClock : IFeedbackClock
    {
        int[] m_Ids = new int[8];
        float[] m_Values = new float[8];
        int m_Count;
        float m_Product = 1f;
        float m_GameScale = 1f;
        bool m_HasGameScale;
        bool m_Driving;

        public float GameScale => m_GameScale;
        public float FeedbackFactor => m_Product;

        public bool IsPaused
        {
            get
            {
                if (FeedbackAccess.IsPaused != null)
                    return FeedbackAccess.IsPaused();
                return FeedbackHooks.IsShellPaused != null && FeedbackHooks.IsShellPaused();
            }
        }

        public void SetGameScale(float scale)
        {
            m_GameScale = scale;
            m_HasGameScale = true;
        }

        public void SetFactor(int id, float factor)
        {
            for (int i = 0; i < m_Count; i++)
            {
                if (m_Ids[i] != id)
                    continue;
                m_Values[i] = factor;
                Recalc();
                return;
            }

            if (m_Count == m_Ids.Length)
            {
                int n = m_Count * 2;
                var ids = new int[n];
                var values = new float[n];
                for (int i = 0; i < m_Count; i++)
                {
                    ids[i] = m_Ids[i];
                    values[i] = m_Values[i];
                }

                m_Ids = ids;
                m_Values = values;
            }

            m_Ids[m_Count] = id;
            m_Values[m_Count] = factor;
            m_Count++;
            Recalc();
        }

        public void ClearFactor(int id)
        {
            for (int i = 0; i < m_Count; i++)
            {
                if (m_Ids[i] != id)
                    continue;
                m_Count--;
                m_Ids[i] = m_Ids[m_Count];
                m_Values[i] = m_Values[m_Count];
                Recalc();
                return;
            }
        }

        public void Apply()
        {
            if (IsPaused)
                return;

            if (!m_HasGameScale)
            {
                float current = Time.timeScale;
                m_GameScale = current > 0.0001f ? current : 1f;
                m_HasGameScale = true;
            }

            if (m_Count == 0)
            {
                if (m_Driving)
                {
                    Time.timeScale = m_GameScale;
                    m_Driving = false;
                }
                else
                {
                    float current = Time.timeScale;
                    if (current > 0.0001f && !Mathf.Approximately(current, m_GameScale))
                        m_GameScale = current;
                }

                return;
            }

            m_Driving = true;
            Time.timeScale = m_GameScale * m_Product;
        }

        void Recalc()
        {
            float p = 1f;
            for (int i = 0; i < m_Count; i++)
                p *= m_Values[i];
            m_Product = p;
        }
    }
}
