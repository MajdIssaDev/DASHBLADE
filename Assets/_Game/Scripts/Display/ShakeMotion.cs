using UnityEngine;

namespace Dashblade.Display
{
    /// <summary>
    /// The movement of one screen shake (F12): it starts at the full distance along the dash, swings back and forth and
    /// dies away evenly. A new start begins again and never adds to the shake before it. Time is game time passed in
    /// through <see cref="Tick"/>.
    /// </summary>
    public sealed class ShakeMotion
    {
        private readonly float distance;
        private readonly float time;
        private readonly float swings;

        private Vector2 direction;
        private float elapsed;

        /// <param name="distance">How far the picture moves at most, in world units.</param>
        /// <param name="time">Seconds until it is still again.</param>
        /// <param name="swings">How many times it swings back and forth in that time.</param>
        public ShakeMotion(float distance, float time, float swings)
        {
            this.distance = distance;
            this.time = time;
            this.swings = swings;
            elapsed = time;
        }

        /// <summary>How far the picture is from its normal place now; zero when it is still.</summary>
        public Vector2 Offset
        {
            get
            {
                if (elapsed >= time)
                {
                    return Vector2.zero;
                }

                float share = elapsed / time;
                return direction * (distance * (1f - share) * Mathf.Cos(2f * Mathf.PI * swings * share));
            }
        }

        /// <summary>
        /// How far the camera has to be from its normal place, so that the picture moves by <see cref="Offset"/>: the
        /// other way.
        /// </summary>
        public Vector2 CameraOffset => -Offset;

        /// <summary>Starts the shake (again) along <paramref name="direction"/>, a unit vector.</summary>
        public void Start(Vector2 direction)
        {
            this.direction = direction;
            elapsed = 0f;
        }

        /// <summary>Advances game time. Steps of 0 or less are ignored.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f && elapsed < time)
            {
                elapsed += deltaTime;
            }
        }
    }
}
