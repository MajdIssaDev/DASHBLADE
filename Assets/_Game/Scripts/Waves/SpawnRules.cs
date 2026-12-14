using System;

namespace Dashblade.Waves
{
    /// <summary>
    /// The numbers in the spawn rules (run-length fix amendment). The spec's values: spawn area x −14 to 14 and y −7 to
    /// 7 (2 units of floor from every wall); at least 6 units from the player; at least 3 units in x or in y from every
    /// pillar centre (2 units of floor beyond a 2 × 2 pillar's edge); at least 3 units from the group's other enemies;
    /// a grid of 0.5 units. Every limit is inclusive: a point exactly on a limit passes.
    /// </summary>
    public sealed class SpawnRules
    {
        /// <summary>The smallest grid step accepted (spec edge case: at 0.1 the spawn area has 281 × 141 points).</summary>
        public const float MinGridStep = 0.1f;

        public SpawnRules(
            float minX,
            float maxX,
            float minY,
            float maxY,
            float minDistanceFromPlayer,
            float minOffsetFromPillars,
            float minGapBetweenEnemies,
            float gridStep)
        {
            if (!(minX <= maxX))
            {
                throw new ArgumentException($"minX ({minX}) must not be above maxX ({maxX}).", nameof(minX));
            }

            if (!(minY <= maxY))
            {
                throw new ArgumentException($"minY ({minY}) must not be above maxY ({maxY}).", nameof(minY));
            }

            if (!(minDistanceFromPlayer >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(minDistanceFromPlayer), minDistanceFromPlayer, "Must be 0 or more.");
            }

            if (!(minOffsetFromPillars >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(minOffsetFromPillars), minOffsetFromPillars, "Must be 0 or more.");
            }

            if (!(minGapBetweenEnemies >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(minGapBetweenEnemies), minGapBetweenEnemies, "Must be 0 or more.");
            }

            // A smaller step would stall every group spawn or fail to allocate the grid (review finding 1).
            if (!(gridStep >= MinGridStep))
            {
                throw new ArgumentOutOfRangeException(nameof(gridStep), gridStep, $"Must be {MinGridStep} or more.");
            }

            MinX = minX;
            MaxX = maxX;
            MinY = minY;
            MaxY = maxY;
            MinDistanceFromPlayer = minDistanceFromPlayer;
            MinOffsetFromPillars = minOffsetFromPillars;
            MinGapBetweenEnemies = minGapBetweenEnemies;
            GridStep = gridStep;
        }

        /// <summary>Lowest enemy centre x (spec: −14).</summary>
        public float MinX { get; }

        /// <summary>Highest enemy centre x (spec: 14).</summary>
        public float MaxX { get; }

        /// <summary>Lowest enemy centre y (spec: −7).</summary>
        public float MinY { get; }

        /// <summary>Highest enemy centre y (spec: 7).</summary>
        public float MaxY { get; }

        /// <summary>Straight-line distance from every enemy centre to the player's centre, at least (spec: 6).</summary>
        public float MinDistanceFromPlayer { get; }

        /// <summary>Every enemy centre differs from every pillar centre by at least this in x or in y (spec: 3).</summary>
        public float MinOffsetFromPillars { get; }

        /// <summary>Straight-line distance between any two enemy centres of a group, at least (spec: 3).</summary>
        public float MinGapBetweenEnemies { get; }

        /// <summary>Spacing of the grid of candidate points, starting at (Min X, Min Y) (spec: 0.5).</summary>
        public float GridStep { get; }
    }
}
