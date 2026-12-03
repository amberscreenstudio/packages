using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class AudioOneShotFeedback : Feedback
    {
        public AudioClip clip;
        public float volumeMin = 0.9f;
        public float volumeMax = 1f;
        public float pitchMin = 0.95f;
        public float pitchMax = 1.05f;

        AudioSource m_Source;

        protected override void OnPlay(float scale, float effectDuration)
        {
            if (clip == null || Owner == null)
                return;
            if (m_Source == null)
            {
                m_Source = Owner.GetComponent<AudioSource>();
                if (m_Source == null)
                    m_Source = Owner.gameObject.AddComponent<AudioSource>();
                m_Source.playOnAwake = false;
            }

            float vol = Mathf.Lerp(volumeMin, volumeMax, FeedbackAccess.Random01()) * scale;
            if (vol < 0f)
                vol = 0f;
            float pitch = Mathf.Lerp(pitchMin, pitchMax, FeedbackAccess.Random01());
            if (pitch < 0.01f)
                pitch = 0.01f;
            m_Source.pitch = pitch;
            m_Source.PlayOneShot(clip, vol);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale) => false;
    }
}
