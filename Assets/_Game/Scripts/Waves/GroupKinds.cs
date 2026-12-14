using System;
using System.Collections.Generic;

namespace Dashblade.Waves
{
    /// <summary>
    /// Which kind each enemy of a group is (run-length fix). A wave whose first group (its enemy entries in
    /// <c>WaveConfig</c>) is all one kind gives only that kind; a wave with both kinds alternates Charger, Turret,
    /// Charger… starting with a Charger, so the two kinds differ by at most one and any extra one is a Charger.
    /// </summary>
    public static class GroupKinds
    {
        /// <param name="firstGroup">The wave's enemy entries; only their kinds are read. At least one.</param>
        /// <param name="size">How many enemies the group has. At least 1.</param>
        /// <returns>One kind per enemy of the group, in order.</returns>
        public static EnemyKind[] For(IReadOnlyList<WaveEnemy> firstGroup, int size)
        {
            if (firstGroup == null)
            {
                throw new ArgumentNullException(nameof(firstGroup));
            }

            if (firstGroup.Count == 0)
            {
                throw new ArgumentException("The wave has no enemy entries to take the kinds from.", nameof(firstGroup));
            }

            if (size < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "A group needs at least 1 enemy.");
            }

            EnemyKind only = firstGroup[0].Kind;
            bool mixed = false;
            for (int i = 1; i < firstGroup.Count; i++)
            {
                if (firstGroup[i].Kind != only)
                {
                    mixed = true;
                    break;
                }
            }

            var kinds = new EnemyKind[size];
            for (int i = 0; i < size; i++)
            {
                kinds[i] = !mixed ? only : (i % 2 == 0 ? EnemyKind.Charger : EnemyKind.Turret);
            }

            return kinds;
        }
    }
}
