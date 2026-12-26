using System;
using System.Collections.Generic;

namespace Dashblade.Audio
{
    /// <summary>How a sound is played: its pitch, its side, its volume and its voice (F08d). Plain C#.</summary>
    public static class SoundRules
    {
        /// <summary>
        /// 1 for a sound that is always the same. Otherwise a pitch between 1 - variation and 1 + variation, for a
        /// random number from 0 to 1.
        /// </summary>
        public static float PitchFor(float random, bool varies, float variation)
        {
            return varies ? 1f + (Clamp(random, 0f, 1f) * 2f - 1f) * variation : 1f;
        }

        /// <summary>
        /// The side of a sound at x, from -limit (left) to limit (right), reached half a width away from the middle.
        /// </summary>
        public static float PanFor(float x, float halfWidth, float limit)
        {
            return halfWidth > 0f ? Clamp(x / halfWidth, -1f, 1f) * limit : 0f;
        }

        /// <summary>
        /// The volume of one of several identical sounds that start on the same frame. Identical sounds add up, so they
        /// share the volume of one.
        /// </summary>
        public static float VolumeFor(float volume, int together)
        {
            return together > 1 ? volume / together : volume;
        }

        /// <summary>The voice for a new sound: a free one or, if all are busy, the one that started first.</summary>
        public static int PickVoice(IReadOnlyList<bool> busy, IReadOnlyList<int> startOrder)
        {
            int oldest = 0;
            for (int i = 0; i < busy.Count; i++)
            {
                if (!busy[i])
                {
                    return i;
                }

                if (startOrder[i] < startOrder[oldest])
                {
                    oldest = i;
                }
            }

            return oldest;
        }

        private static float Clamp(float value, float min, float max) => Math.Max(min, Math.Min(max, value));
    }
}
