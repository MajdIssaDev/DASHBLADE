using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// The timeline of a kill's mini-shockwave (F09): a ring outline that grows linearly from Start Width to End Width
    /// units across while fading from opaque to transparent over Duration, starting at the hit. With Duration 0 there
    /// is no ring. Enemies get a ring; projectiles never do.
    /// </summary>
    public sealed class ShockwaveTimeline
    {
        // The small allowance absorbs float rounding in summed frame times, so the ring never runs a frame long.
        private const float Allowance = 1e-5f;

        private readonly float startWidth;
        private readonly float endWidth;

        public ShockwaveTimeline(float duration, float startWidth, float endWidth)
        {
            Duration = Mathf.Max(0f, duration);
            this.startWidth = Mathf.Max(0f, startWidth);
            this.endWidth = Mathf.Max(0f, endWidth);
        }

        /// <summary>Seconds the ring grows and fades, starting at the hit (the config's Shockwave Time).</summary>
        public float Duration { get; }

        /// <summary>True if this timeline shows a ring at all (Duration above 0).</summary>
        public bool HasRing => Duration > 0f;

        /// <summary>
        /// The timeline for a destroyed target: enemies (<paramref name="countsAsKill"/> on) get a ring over
        /// <paramref name="duration"/>; projectiles never get a ring.
        /// </summary>
        public static ShockwaveTimeline ForTarget(bool countsAsKill, float duration, float startWidth, float endWidth)
        {
            return new ShockwaveTimeline(countsAsKill ? duration : 0f, startWidth, endWidth);
        }

        /// <summary>The ring's outer width in units at <paramref name="elapsed"/>: Start Width at the hit, End Width from Duration on.</summary>
        public float Width(float elapsed)
        {
            return Mathf.Lerp(startWidth, endWidth, Progress(elapsed));
        }

        /// <summary>Opacity multiplier: 1 at the hit, falling linearly to 0 at Duration.</summary>
        public float Alpha(float elapsed)
        {
            return 1f - Progress(elapsed);
        }

        /// <summary>True once the ring has run its Duration (it can be removed). Always true without a ring.</summary>
        public bool IsFinished(float elapsed)
        {
            return elapsed >= Duration - Allowance;
        }

        /// <summary>The ring colour at <paramref name="elapsed"/>: <paramref name="colour"/> with its alpha scaled by <see cref="Alpha"/>.</summary>
        public Color Colour(float elapsed, Color colour)
        {
            colour.a *= Alpha(elapsed);
            return colour;
        }

        // 0 at the hit, 1 from Duration on (1 at once without a ring).
        private float Progress(float elapsed)
        {
            return Duration <= 0f ? 1f : Mathf.Clamp01(elapsed / Duration);
        }
    }
}
