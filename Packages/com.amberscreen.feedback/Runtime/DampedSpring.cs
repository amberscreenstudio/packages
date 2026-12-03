using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>Damped spring on an offset that settles at zero. No allocations.</summary>
    struct DampedSpring
    {
        public Vector3 value;
        public Vector3 velocity;
        public float omega;
        public float zeta;

        public void Kick(Vector3 initialVelocity, float frequencyHz, float dampingRatio)
        {
            value = Vector3.zero;
            velocity = initialVelocity;
            float hz = frequencyHz < 0.01f ? 0.01f : frequencyHz;
            omega = hz * (Mathf.PI * 2f);
            zeta = dampingRatio < 0f ? 0f : dampingRatio;
        }

        public void Tick(float dt)
        {
            if (dt <= 0f)
                return;
            if (dt > 0.05f)
                dt = 0.05f;
            float w = omega;
            float damp = 2f * zeta * w;
            Vector3 accel = value * (-w * w) - velocity * damp;
            velocity += accel * dt;
            value += velocity * dt;
        }

        public bool Settled(float eps)
        {
            return value.sqrMagnitude <= eps && velocity.sqrMagnitude <= eps;
        }
    }
}
