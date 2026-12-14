using System;
using System.Collections.Generic;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Random safe spawn positions (run-length fix amendment, criteria 4–7 and 13, edge cases on positions): every
    /// enemy of a group appears on a 0.5-unit grid inside x −14 to 14 and y −7 to 7, at least 3 units in x or in y from
    /// every pillar centre, at least 6 units from the player and at least 3 units from the group's other enemies.
    /// </summary>
    public sealed class SpawnPositionsTests
    {
        // Absorbs float rounding, so a point exactly on a limit passes (every limit is inclusive).
        private const float Tolerance = 0.0001f;

        private static readonly ArenaLayout[] Layouts = { ArenaLayout.A, ArenaLayout.B, ArenaLayout.C };

        // The player start, the middle, a corner and a bottom edge of the floor.
        private static readonly ArenaPoint[] Players =
        {
            SpecArena.PlayerStart, new ArenaPoint(0f, 0f), new ArenaPoint(14f, 6f), new ArenaPoint(-5f, -7.5f),
        };

        /// <summary>The spec's spawn rules (criterion 10).</summary>
        private static SpawnRules SpecRules() => new SpawnRules(
            minX: -14f,
            maxX: 14f,
            minY: -7f,
            maxY: 7f,
            minDistanceFromPlayer: 6f,
            minOffsetFromPillars: 3f,
            minGapBetweenEnemies: 3f,
            gridStep: 0.5f);

        /// <summary>One eight-enemy group for every layout and every player position, from a seeded random source.</summary>
        private static IEnumerable<(ArenaLayout layout, ArenaPoint player, ArenaPoint[] points)> Groups()
        {
            var random = new Random(20261214);
            foreach (ArenaLayout layout in Layouts)
            {
                foreach (ArenaPoint player in Players)
                {
                    ArenaPoint[] points = SpawnPositions.Pick(8, player, SpecArena.Layout(layout), SpecRules(), random.Next);
                    Assert.That(points.Length, Is.EqualTo(8), $"Layout {layout}, player {player}");
                    yield return (layout, player, points);
                }
            }
        }

        [Test]
        public void EveryPoint_IsInsideTheSpawnArea()
        {
            foreach (var (layout, player, points) in Groups())
            {
                foreach (ArenaPoint p in points)
                {
                    Assert.That(p.X, Is.InRange(-14f - Tolerance, 14f + Tolerance), $"Layout {layout}, player {player}, point {p}");
                    Assert.That(p.Y, Is.InRange(-7f - Tolerance, 7f + Tolerance), $"Layout {layout}, player {player}, point {p}");
                }
            }
        }

        [Test]
        public void EveryPoint_IsOnTheGrid()
        {
            foreach (var (layout, player, points) in Groups())
            {
                foreach (ArenaPoint p in points)
                {
                    Assert.That(IsOnGrid(p, SpecRules()), Is.True, $"Layout {layout}, player {player}, point {p}");
                }
            }
        }

        [Test]
        public void EveryPoint_IsFarEnoughFromThePlayer()
        {
            foreach (var (layout, player, points) in Groups())
            {
                foreach (ArenaPoint p in points)
                {
                    Assert.That(Distance(p, player), Is.GreaterThanOrEqualTo(6f - Tolerance), $"Layout {layout}, player {player}, point {p}");
                }
            }
        }

        [Test]
        public void EveryPoint_ClearsEveryPillarOnOneAxis()
        {
            foreach (var (layout, player, points) in Groups())
            {
                foreach (ArenaPoint p in points)
                {
                    foreach (ArenaPoint pillar in SpecArena.Layout(layout))
                    {
                        Assert.That(ClearOfPillar(p, pillar, 3f), Is.True, $"Layout {layout}, player {player}, point {p}, pillar {pillar}");
                    }
                }
            }
        }

        [Test]
        public void PointsOfAGroup_AreFarEnoughApart()
        {
            foreach (var (layout, player, points) in Groups())
            {
                for (int i = 0; i < points.Length; i++)
                {
                    for (int j = i + 1; j < points.Length; j++)
                    {
                        Assert.That(Distance(points[i], points[j]), Is.GreaterThanOrEqualTo(3f - Tolerance), $"Layout {layout}, player {player}, points {points[i]} and {points[j]}");
                    }
                }
            }
        }

        [Test]
        public void SamePicks_SamePoints()
        {
            ArenaPoint[] first = SpawnPositions.Pick(8, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.B), SpecRules(), new Random(7).Next);
            ArenaPoint[] second = SpawnPositions.Pick(8, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.B), SpecRules(), new Random(7).Next);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void DifferentPicks_DifferentPoints()
        {
            ArenaPoint[] lowest = SpawnPositions.Pick(3, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.A), SpecRules(), _ => 0);
            ArenaPoint[] highest = SpawnPositions.Pick(3, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.A), SpecRules(), n => n - 1);

            Assert.That(highest[0], Is.Not.EqualTo(lowest[0]));

            ArenaPoint[] seeded1 = SpawnPositions.Pick(8, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.A), SpecRules(), new Random(1).Next);
            ArenaPoint[] seeded2 = SpawnPositions.Pick(8, SpecArena.PlayerStart, SpecArena.Layout(ArenaLayout.A), SpecRules(), new Random(2).Next);
            Assert.That(seeded2, Is.Not.EqualTo(seeded1));
        }

        [Test]
        public void EightEnemies_FitOnEveryLayout_FromManyPlayerPositions()
        {
            SpawnRules rules = SpecRules();
            var random = new Random(4242);
            var failures = new List<string>();
            int groups = 0;

            foreach (ArenaLayout layout in Layouts)
            {
                ArenaPoint[] pillars = SpecArena.Layout(layout);

                // The player anywhere on the floor (walls at x = ±16 and y = ±9), on a 1-unit grid.
                for (int x = -15; x <= 15; x++)
                {
                    for (int y = -8; y <= 8; y++)
                    {
                        var player = new ArenaPoint(x, y);
                        ArenaPoint[] points = SpawnPositions.Pick(8, player, pillars, rules, random.Next);
                        groups++;
                        string problem = BrokenRule(points, 8, player, pillars, rules);
                        if (problem != null)
                        {
                            failures.Add($"Layout {layout}, player {player}: {problem}");
                        }
                    }
                }
            }

            Assert.That(groups, Is.EqualTo(3 * 31 * 17));
            Assert.That(failures, Is.Empty, string.Join("\n", failures.Take(10)));
        }

        [Test]
        public void Pick_IsAskedForTheFreePointCount()
        {
            SpawnRules rules = SpecRules();
            ArenaPoint[] pillars = SpecArena.Layout(ArenaLayout.C);
            var bounds = new List<int>();
            var random = new Random(99);

            SpawnPositions.Pick(8, SpecArena.PlayerStart, pillars, rules, n =>
            {
                bounds.Add(n);
                return random.Next(n);
            });

            // Once per enemy; the first enemy chooses among every grid point clear of the pillars and the player.
            Assert.That(bounds.Count, Is.EqualTo(8));
            Assert.That(bounds.All(b => b > 0), Is.True, string.Join(", ", bounds));
            Assert.That(bounds[0], Is.EqualTo(CountPointsClearOfPillarsAndPlayer(SpecArena.PlayerStart, pillars, rules)));

            // Each placed enemy only takes points away.
            for (int i = 1; i < bounds.Count; i++)
            {
                Assert.That(bounds[i], Is.LessThan(bounds[i - 1]), string.Join(", ", bounds));
            }
        }

        [Test]
        public void Fallback_NoPointPassesTheGap_TakesTheFarthestClearPoint()
        {
            // A tiny spawn area: the grid points are (0, 0), (0.5, 0) and (1, 0).
            var tiny = new SpawnRules(0f, 1f, 0f, 0f, 6f, 3f, 3f, 0.5f);
            var player = new ArenaPoint(-10f, 0f);
            var bounds = new List<int>();

            ArenaPoint[] points = SpawnPositions.Pick(3, player, new ArenaPoint[0], tiny, n =>
            {
                bounds.Add(n);
                return 0;
            });

            // The first enemy picks among all three; the others find no point 3 units from it, so each takes the
            // point farthest from the player, ignoring the gap, without asking the random source.
            Assert.That(points, Is.EqualTo(new[] { new ArenaPoint(0f, 0f), new ArenaPoint(1f, 0f), new ArenaPoint(1f, 0f) }));
            Assert.That(bounds, Is.EqualTo(new[] { 3 }));

            // A pillar still counts in the fallback: (1, 0) is blocked, so (0.5, 0) is the farthest clear point.
            var blocking = new SpawnRules(0f, 1f, 0f, 0f, 6f, 0.4f, 3f, 0.5f);
            ArenaPoint[] withPillar = SpawnPositions.Pick(2, player, new[] { new ArenaPoint(1f, 0f) }, blocking, _ => 0);
            Assert.That(withPillar, Is.EqualTo(new[] { new ArenaPoint(0f, 0f), new ArenaPoint(0.5f, 0f) }));

            // No point is far enough from the player either: (0, 0) and (1, 0) tie at 0.5; the first in grid order wins.
            ArenaPoint[] tied = SpawnPositions.Pick(1, new ArenaPoint(0.5f, 0f), new ArenaPoint[0], tiny, _ => throw new AssertionException("pick must not be asked"));
            Assert.That(tied, Is.EqualTo(new[] { new ArenaPoint(0f, 0f) }));
        }

        [Test]
        public void NoPointClearOfPillars_Throws()
        {
            var rules = new SpawnRules(0f, 1f, 0f, 1f, 0f, 3f, 0f, 0.5f);
            ArenaPoint[] pillar = { new ArenaPoint(0.5f, 0.5f) };

            Assert.Throws<ArgumentException>(() => SpawnPositions.Pick(2, new ArenaPoint(-10f, 0f), pillar, rules, _ => 0));

            // Also for no enemies, so the wrapper can check its config when the run starts.
            Assert.Throws<ArgumentException>(() => SpawnPositions.Pick(0, new ArenaPoint(-10f, 0f), pillar, rules, _ => 0));
        }

        [Test]
        public void SpawnRules_RejectsBadValues()
        {
            Assert.Throws<ArgumentException>(() => new SpawnRules(1f, 0f, -7f, 7f, 6f, 3f, 3f, 0.5f));
            Assert.Throws<ArgumentException>(() => new SpawnRules(-14f, 14f, 1f, 0f, 6f, 3f, 3f, 0.5f));
            Assert.Throws<ArgumentException>(() => new SpawnRules(float.NaN, 14f, -7f, 7f, 6f, 3f, 3f, 0.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, 6f, 3f, 3f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, 6f, 3f, 3f, -0.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, 6f, 3f, 3f, float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, -1f, 3f, 3f, 0.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, 6f, -1f, 3f, 0.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SpawnRules(-14f, 14f, -7f, 7f, 6f, 3f, -1f, 0.5f));

            // Equal limits and zero distances are allowed.
            Assert.DoesNotThrow(() => new SpawnRules(0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.5f));
        }

        [Test]
        public void Pick_RejectsBadArguments()
        {
            ArenaPoint[] pillars = SpecArena.Layout(ArenaLayout.A);
            Assert.Throws<ArgumentOutOfRangeException>(() => SpawnPositions.Pick(-1, SpecArena.PlayerStart, pillars, SpecRules(), _ => 0));
            Assert.Throws<ArgumentNullException>(() => SpawnPositions.Pick(3, SpecArena.PlayerStart, null, SpecRules(), _ => 0));
            Assert.Throws<ArgumentNullException>(() => SpawnPositions.Pick(3, SpecArena.PlayerStart, pillars, null, _ => 0));
            Assert.Throws<ArgumentNullException>(() => SpawnPositions.Pick(3, SpecArena.PlayerStart, pillars, SpecRules(), null));

            // A random source that answers outside 0 to bound − 1.
            Assert.Throws<InvalidOperationException>(() => SpawnPositions.Pick(3, SpecArena.PlayerStart, pillars, SpecRules(), n => n));
            Assert.Throws<InvalidOperationException>(() => SpawnPositions.Pick(3, SpecArena.PlayerStart, pillars, SpecRules(), _ => -1));
        }

        // ---------- Helpers ----------

        private static float Distance(ArenaPoint a, ArenaPoint b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt((dx * dx) + (dy * dy));
        }

        private static bool ClearOfPillar(ArenaPoint p, ArenaPoint pillar, float minOffset) =>
            Math.Abs(p.X - pillar.X) >= minOffset - Tolerance || Math.Abs(p.Y - pillar.Y) >= minOffset - Tolerance;

        private static bool IsOnGrid(ArenaPoint p, SpawnRules rules)
        {
            double i = (p.X - rules.MinX) / rules.GridStep;
            double j = (p.Y - rules.MinY) / rules.GridStep;
            return Math.Abs(i - Math.Round(i)) < 0.001 && Math.Abs(j - Math.Round(j)) < 0.001;
        }

        /// <summary>The first spawn rule a group breaks, or null if it follows them all.</summary>
        private static string BrokenRule(ArenaPoint[] points, int count, ArenaPoint player, ArenaPoint[] pillars, SpawnRules rules)
        {
            if (points.Length != count)
            {
                return $"{points.Length} points for {count} enemies";
            }

            for (int i = 0; i < points.Length; i++)
            {
                ArenaPoint p = points[i];
                if (p.X < rules.MinX - Tolerance || p.X > rules.MaxX + Tolerance || p.Y < rules.MinY - Tolerance || p.Y > rules.MaxY + Tolerance)
                {
                    return $"{p} is outside the spawn area";
                }

                if (!IsOnGrid(p, rules))
                {
                    return $"{p} is not on the grid";
                }

                if (Distance(p, player) < rules.MinDistanceFromPlayer - Tolerance)
                {
                    return $"{p} is {Distance(p, player):0.###} from the player";
                }

                foreach (ArenaPoint pillar in pillars)
                {
                    if (!ClearOfPillar(p, pillar, rules.MinOffsetFromPillars))
                    {
                        return $"{p} is too close to the pillar {pillar}";
                    }
                }

                for (int j = i + 1; j < points.Length; j++)
                {
                    if (Distance(p, points[j]) < rules.MinGapBetweenEnemies - Tolerance)
                    {
                        return $"{p} and {points[j]} are {Distance(p, points[j]):0.###} apart";
                    }
                }
            }

            return null;
        }

        private static int CountPointsClearOfPillarsAndPlayer(ArenaPoint player, ArenaPoint[] pillars, SpawnRules rules)
        {
            int count = 0;
            int columns = (int)Math.Round((rules.MaxX - rules.MinX) / rules.GridStep) + 1;
            int rows = (int)Math.Round((rules.MaxY - rules.MinY) / rules.GridStep) + 1;
            for (int i = 0; i < columns; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    var p = new ArenaPoint(rules.MinX + (i * rules.GridStep), rules.MinY + (j * rules.GridStep));
                    if (Distance(p, player) >= rules.MinDistanceFromPlayer - Tolerance && pillars.All(pillar => ClearOfPillar(p, pillar, rules.MinOffsetFromPillars)))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }
}
