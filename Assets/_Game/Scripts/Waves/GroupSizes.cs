using System;

namespace Dashblade.Waves
{
    /// <summary>
    /// Rolls how many enemies each group of one wave has (run-length fix). Group 1 has the wave's own size (F05: 3, 3
    /// or 4); each later group has Extra Per Group Min plus a random 0 to (Max − Min) more enemies than the group
    /// before it, so every step is between Min and Max, both included. Call once per wave when the run starts and keep
    /// the result for the whole run.
    /// </summary>
    public static class GroupSizes
    {
        /// <param name="firstSize">Group 1's size: the wave's enemy entries in <c>WaveConfig</c>. At least 1.</param>
        /// <param name="groupCount">How many groups the wave arrives in. At least 1.</param>
        /// <param name="extraMin">The fewest extra enemies a later group has over the one before (spec: 1). 0 or more.</param>
        /// <param name="extraMax">The most extra enemies a later group has over the one before (spec: 2). At least <paramref name="extraMin"/>.</param>
        /// <param name="pick">
        /// Returns a uniformly random whole number from 0 up to, but not including, its argument. In the game:
        /// <c>n =&gt; UnityEngine.Random.Range(0, n)</c>. Called once per later group, with Max − Min + 1 (also when
        /// that is 1), and never for group 1.
        /// </param>
        /// <returns>One size per group, in order.</returns>
        public static int[] Roll(int firstSize, int groupCount, int extraMin, int extraMax, Func<int, int> pick)
        {
            if (firstSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(firstSize), firstSize, "A group needs at least 1 enemy.");
            }

            if (groupCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(groupCount), groupCount, "A wave needs at least one group.");
            }

            if (extraMin < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(extraMin), extraMin, "Must be 0 or more.");
            }

            if (extraMax < extraMin)
            {
                throw new ArgumentOutOfRangeException(nameof(extraMax), extraMax, $"Must not be below Extra Per Group Min ({extraMin}).");
            }

            if (pick == null)
            {
                throw new ArgumentNullException(nameof(pick));
            }

            int width = extraMax - extraMin + 1;
            var sizes = new int[groupCount];
            sizes[0] = firstSize;
            for (int i = 1; i < groupCount; i++)
            {
                int extra = pick(width);
                if (extra < 0 || extra >= width)
                {
                    throw new InvalidOperationException($"The random source returned {extra}; it must return 0 to {width - 1}.");
                }

                sizes[i] = sizes[i - 1] + extraMin + extra;
            }

            return sizes;
        }
    }
}
