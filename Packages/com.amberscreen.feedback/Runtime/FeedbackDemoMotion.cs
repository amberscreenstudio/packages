using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>Moves on scaled time so hit-stop and slow motion are visible.</summary>
    public sealed class FeedbackDemoMotion : MonoBehaviour
    {
        public float speed = 1.4f;
        public float distance = 1.6f;

        Vector3 m_Origin;

        void Awake()
        {
            m_Origin = transform.position;
        }

        void Update()
        {
            float x = Mathf.Sin(Time.time * speed) * distance;
            var position = m_Origin;
            position.x += x;
            transform.position = position;
        }
    }
}
