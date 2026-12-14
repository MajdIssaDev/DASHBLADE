using System;
using System.Collections.Generic;

namespace Dashblade.Waves
{
    /// <summary>
    /// Picks where each enemy of a group appears (run-length fix amendment), as a pure function over plain numbers.
    /// <para>
    /// The candidates are the grid points (Min X + i × Grid Step, Min Y + j × Grid Step) inside the spawn area, edges
    /// included, in a fixed order: x ascending, then y ascending. A point is clear of the pillars when, for every pillar
    /// centre, it differs by at least Min Offset From Pillars in x or in y. For each enemy in turn, the free points are
    /// the points clear of the pillars, at least Min Distance From Player from the player and at least Min Gap Between
    /// Enemies from every enemy already placed in this group, kept in that order; the enemy takes
    /// <c>free[pick(free.Count)]</c>.
    /// </para>
    /// <para>
    /// Fallback, when no point is free (never seen with the spec's numbers and layouts): the enemy takes the point clear
    /// of the pillars that is farthest from the player, even if it is too close to another enemy (or to the player);
    /// on a tie the first in the order above wins, and the random source is not asked. No point clear of the pillars at
    /// all is a config error and throws, whatever the count.
    /// </para>
    /// </summary>
    public static class SpawnPositions
    {
        // Absorbs float rounding, so a point exactly on a limit passes (every limit is inclusive).
        private const float Tolerance = 0.0001f;

        /// <param name="count">How many enemies the group has. 0 or more; with 0 nothing is placed, but the rules and pillars are still checked.</param>
        /// <param name="player">The player's centre at the moment the group starts fading in.</param>
        /// <param name="pillars">The run's pillar centres.</param>
        /// <param name="rules">The spawn rules' numbers.</param>
        /// <param name="pick">
        /// Returns a uniformly random whole number from 0 up to, but not including, its argument. In the game:
        /// <c>n =&gt; UnityEngine.Random.Range(0, n)</c>. Called once per enemy that has a free point, always with 1 or more.
        /// </param>
        /// <returns>One centre per enemy, in order.</returns>
        /// <exception cref="ArgumentException">No grid point of the spawn area is clear of every pillar.</exception>
        /// <exception cref="InvalidOperationException">The random source answered outside 0 to its argument − 1.</exception>
        public static ArenaPoint[] Pick(int count, ArenaPoint player, IReadOnlyList<ArenaPoint> pillars, SpawnRules rules, Func<int, int> pick)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Must be 0 or more.");
            }

            if (pillars == null)
            {
                throw new ArgumentNullException(nameof(pillars));
            }

            if (rules == null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            if (pick == null)
            {
                throw new ArgumentNullException(nameof(pick));
            }

            List<ArenaPoint> clear = PointsClearOfPillars(pillars, rules);
            if (clear.Count == 0)
            {
                throw new ArgumentException(
                    $"No grid point of the spawn area (x {rules.MinX} to {rules.MaxX}, y {rules.MinY} to {rules.MaxY}, step {rules.GridStep}) is at least {rules.MinOffsetFromPillars} units in x or in y from every pillar.",
                    nameof(pillars));
            }

            var placed = new ArenaPoint[count];
            var free = new List<ArenaPoint>(clear.Count);
            for (int k = 0; k < count; k++)
            {
                free.Clear();
                foreach (ArenaPoint point in clear)
                {
                    if (IsFree(point, player, placed, k, rules))
                    {
                        free.Add(point);
                    }
                }

                if (free.Count == 0)
                {
                    placed[k] = FarthestFrom(player, clear);
                    continue;
                }

                int index = pick(free.Count);
                if (index < 0 || index >= free.Count)
                {
                    throw new InvalidOperationException($"The random source returned {index}; it must return 0 to {free.Count - 1}.");
                }

                placed[k] = free[index];
            }

            return placed;
        }

        private static List<ArenaPoint> PointsClearOfPillars(IReadOnlyList<ArenaPoint> pillars, SpawnRules rules)
        {
            // Each point is Min + index × step (no running sum), so the grid does not drift.
            int columns = (int)Math.Floor(((rules.MaxX - rules.MinX) / rules.GridStep) + Tolerance) + 1;
            int rows = (int)Math.Floor(((rules.MaxY - rules.MinY) / rules.GridStep) + Tolerance) + 1;
            var clear = new List<ArenaPoint>(columns * rows);
            for (int i = 0; i < columns; i++)
            {
                float x = rules.MinX + (i * rules.GridStep);
                for (int j = 0; j < rows; j++)
                {
                    var point = new ArenaPoint(x, rules.MinY + (j * rules.GridStep));
                    if (IsClearOfPillars(point, pillars, rules.MinOffsetFromPillars))
                    {
                        clear.Add(point);
                    }
                }
            }

            return clear;
        }

        private static bool IsClearOfPillars(ArenaPoint point, IReadOnlyList<ArenaPoint> pillars, float minOffset)
        {
            for (int p = 0; p < pillars.Count; p++)
            {
                ArenaPoint pillar = pillars[p];
                if (Math.Abs(point.X - pillar.X) < minOffset - Tolerance && Math.Abs(point.Y - pillar.Y) < minOffset - Tolerance)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsFree(ArenaPoint point, ArenaPoint player, ArenaPoint[] placed, int placedCount, SpawnRules rules)
        {
            if (Distance(point, player) < rules.MinDistanceFromPlayer - Tolerance)
            {
                return false;
            }

            for (int e = 0; e < placedCount; e++)
            {
                if (Distance(point, placed[e]) < rules.MinGapBetweenEnemies - Tolerance)
                {
                    return false;
                }
            }

            return true;
        }

        private static ArenaPoint FarthestFrom(ArenaPoint player, List<ArenaPoint> points)
        {
            ArenaPoint farthest = points[0];
            float farthestDistance = Distance(farthest, player);
            for (int i = 1; i < points.Count; i++)
            {
                float distance = Distance(points[i], player);

                // Strictly farther only: on a tie the first point in grid order stays.
                if (distance > farthestDistance)
                {
                    farthest = points[i];
                    farthestDistance = distance;
                }
            }

            return farthest;
        }

        private static float Distance(ArenaPoint a, ArenaPoint b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt((dx * dx) + (dy * dy));
        }
    }
}
