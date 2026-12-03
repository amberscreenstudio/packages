using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class RumbleFeedback : Feedback
    {
        public AnimationCurve lowCurve;
        public AnimationCurve highCurve;

        const int MixCapacity = 8;

        static RumbleFeedback[] s_Active = new RumbleFeedback[MixCapacity];
        static float[] s_Low = new float[MixCapacity];
        static float[] s_High = new float[MixCapacity];
        static int s_Count;

        float m_Time;
        bool m_Driving;

        internal static void ResetMix()
        {
            for (int i = 0; i < s_Count; i++)
                s_Active[i] = null;
            s_Count = 0;
        }

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Driving = true;
            Write(0f, scale);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            float u = m_Time / length;
            if (u >= 1f)
                return false;
            Write(u, scale);
            return true;
        }

        protected override void OnStop()
        {
            if (!m_Driving)
                return;
            m_Driving = false;
            Remove(this);
        }

        void Write(float u, float scale)
        {
            float low = Sample(lowCurve, u) * scale;
            float high = Sample(highCurve, u) * scale;
            if (low < 0f) low = 0f;
            if (high < 0f) high = 0f;
            Set(this, low, high);
        }

        static void Set(RumbleFeedback source, float low, float high)
        {
            int index = IndexOf(source);
            if (index < 0)
            {
                if (s_Count == s_Active.Length)
                    Grow();
                index = s_Count;
                s_Active[index] = source;
                s_Count++;
            }

            s_Low[index] = low;
            s_High[index] = high;
            Push();
        }

        static void Remove(RumbleFeedback source)
        {
            int index = IndexOf(source);
            if (index < 0)
                return;
            s_Count--;
            s_Active[index] = s_Active[s_Count];
            s_Low[index] = s_Low[s_Count];
            s_High[index] = s_High[s_Count];
            s_Active[s_Count] = null;
            Push();
        }

        static void Push()
        {
            float low = 0f;
            float high = 0f;
            for (int i = 0; i < s_Count; i++)
            {
                if (s_Low[i] > low)
                    low = s_Low[i];
                if (s_High[i] > high)
                    high = s_High[i];
            }

            float multiplier = FeedbackAccess.Clamp01(FeedbackAccess.RumbleMultiplier);
            low = FeedbackAccess.Clamp01(low * multiplier);
            high = FeedbackAccess.Clamp01(high * multiplier);
            FeedbackAccess.ApplyMotors(low, high);
        }

        static int IndexOf(RumbleFeedback source)
        {
            for (int i = 0; i < s_Count; i++)
            {
                if (s_Active[i] == source)
                    return i;
            }

            return -1;
        }

        static void Grow()
        {
            int n = s_Active.Length * 2;
            var active = new RumbleFeedback[n];
            var low = new float[n];
            var high = new float[n];
            for (int i = 0; i < s_Count; i++)
            {
                active[i] = s_Active[i];
                low[i] = s_Low[i];
                high[i] = s_High[i];
            }

            s_Active = active;
            s_Low = low;
            s_High = high;
        }

        static float Sample(AnimationCurve curve, float u)
        {
            if (curve == null || curve.length == 0)
                return 1f;
            return curve.Evaluate(u);
        }
    }
}
