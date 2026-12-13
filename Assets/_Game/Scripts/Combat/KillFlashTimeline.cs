using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// The timeline of a destroyed dash target (F09): a solid flash for Flash Time from the hit, then the F02 fade
    /// from the alive colour to transparent over Fade Time. It is gone at Flash Time + Fade Time.
    /// With Flash Time 0 it is exactly the pre-F09 fade.
    /// </summary>
    public sealed class KillFlashTimeline
    {
        // The small allowance absorbs float rounding in summed frame times, so no phase runs a frame long.
        private const float Allowance = 1e-5f;

        public KillFlashTimeline(float flashTime, float fadeTime)
        {
            FlashTime = Mathf.Max(0f, flashTime);
            FadeTime = Mathf.Max(0f, fadeTime);
        }

        /// <summary>Seconds the target shows the flash colour, starting at the hit.</summary>
        public float FlashTime { get; }

        /// <summary>Seconds the target fades to transparent, starting when the flash ends.</summary>
        public float FadeTime { get; }

        /// <summary>
        /// The timeline for a destroyed target: enemies (<paramref name="countsAsKill"/> on) flash for
        /// <paramref name="flashTime"/>; projectiles never flash and only fade.
        /// </summary>
        public static KillFlashTimeline ForTarget(bool countsAsKill, float flashTime, float fadeTime)
        {
            return new KillFlashTimeline(countsAsKill ? flashTime : 0f, fadeTime);
        }

        /// <summary>True from the hit (<paramref name="elapsed"/> 0) until Flash Time has passed.</summary>
        public bool IsFlashing(float elapsed)
        {
            return elapsed < FlashTime - Allowance;
        }

        /// <summary>Opacity multiplier: 1 during the flash, then falling linearly to 0 over Fade Time.</summary>
        public float FadeAlpha(float elapsed)
        {
            float fadeElapsed = elapsed - FlashTime;
            if (fadeElapsed <= 0f)
            {
                return 1f;
            }

            return FadeTime <= 0f ? 0f : Mathf.Clamp01(1f - fadeElapsed / FadeTime);
        }

        /// <summary>True once the flash and the fade have both run (the target can be removed).</summary>
        public bool IsFinished(float elapsed)
        {
            return elapsed >= FlashTime + FadeTime - Allowance;
        }

        /// <summary>
        /// The sprite colour at <paramref name="elapsed"/>: <paramref name="flash"/> while flashing, otherwise
        /// <paramref name="alive"/> with its alpha scaled by <see cref="FadeAlpha"/>.
        /// </summary>
        public Color SpriteColour(float elapsed, Color alive, Color flash)
        {
            if (IsFlashing(elapsed))
            {
                return flash;
            }

            Color colour = alive;
            colour.a *= FadeAlpha(elapsed);
            return colour;
        }
    }
}
