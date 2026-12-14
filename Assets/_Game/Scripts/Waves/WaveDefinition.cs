using System;
using System.Collections.Generic;

namespace Dashblade.Waves
{
    /// <summary>
    /// The contents of one wave as plain data: the enemies it creates and where, and how many groups of those enemies
    /// it arrives in. The wrapper builds these from <c>WaveConfig</c>; <see cref="WaveRun"/> only needs
    /// <see cref="Count"/> and <see cref="GroupCount"/>.
    /// </summary>
    public sealed class WaveDefinition
    {
        private readonly WaveEnemy[] enemies;

        /// <summary>A wave that arrives as one group (F05).</summary>
        /// <param name="enemies">The wave's enemies. Copied, so later changes to the source do not change the wave.</param>
        public WaveDefinition(IEnumerable<WaveEnemy> enemies)
            : this(enemies, 1)
        {
        }

        /// <param name="enemies">The wave's enemies. Copied, so later changes to the source do not change the wave.</param>
        /// <param name="groupCount">How many times the wave's enemies appear, one group after another (spec start value: 3). At least 1.</param>
        public WaveDefinition(IEnumerable<WaveEnemy> enemies, int groupCount)
        {
            if (enemies == null)
            {
                throw new ArgumentNullException(nameof(enemies));
            }

            if (groupCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(groupCount), groupCount, "A wave needs at least one group.");
            }

            this.enemies = new List<WaveEnemy>(enemies).ToArray();
            GroupCount = groupCount;
        }

        public IReadOnlyList<WaveEnemy> Enemies => enemies;

        /// <summary>How many enemy entries the wave has: group 1's size (F05: 3, 3, 4).</summary>
        public int Count => enemies.Length;

        /// <summary>How many groups the wave arrives in. <see cref="Count"/> is group 1's size; the wrapper rolls the later groups' sizes.</summary>
        public int GroupCount { get; }

        /// <summary>How many of the wave's enemy entries are of the given kind.</summary>
        public int CountOf(EnemyKind kind)
        {
            int count = 0;
            foreach (WaveEnemy enemy in enemies)
            {
                if (enemy.Kind == kind)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
