namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class HitStopFeedback : Feedback
    {
        int m_Id;
        float m_Time;

        protected override void OnPlay(float scale, float effectDuration)
        {
            if (m_Id == 0)
                m_Id = FeedbackTime.RentId();
            m_Time = 0f;
            FeedbackTime.Clock.SetFactor(m_Id, MathfMaxZero(1f - scale));
            FeedbackTime.Clock.Apply();
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            m_Time += unscaledDt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            if (m_Time < length)
                return true;
            Clear();
            return false;
        }

        protected override void OnStop() => Clear();

        void Clear()
        {
            if (m_Id == 0)
                return;
            FeedbackTime.Clock.ClearFactor(m_Id);
            FeedbackTime.Clock.Apply();
        }

        static float MathfMaxZero(float value) => value < 0f ? 0f : value;
    }
}
