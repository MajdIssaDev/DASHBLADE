using System;
using System.Collections.Generic;
using Dashblade.Enemies;
using Dashblade.Waves;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Fix "stuck Chargers": which way a Charger charges when a pillar leaves it no room towards the hero. The arena
    /// here is plain geometry (F05's walls and pillars), so the tests need no scene and no physics.
    /// </summary>
    public sealed class ChargerWayOutTests
    {
        private const float Radius = 0.5f;
        private const float Reach = 1f; // Charger radius + hero radius: at this distance they touch.
        private const float MinLength = 1f;
        private const int MostCharges = 15;

        [TestCase(ArenaLayout.A, 10.51f, 0f, 6f, 0f, 90f)]
        [TestCase(ArenaLayout.B, 11.51f, -2.21f, 6f, -3f, 320f)]
        [TestCase(ArenaLayout.C, -4.49f, 0f, -9f, 0f, 90f)]
        public void StuckAtAPillar_TakesTheShortestChargeWithAClearPath(
            ArenaLayout layout, float x, float y, float heroX, float heroY, float expectedDegrees)
        {
            var arena = new Arena(layout);
            var from = new Vector2(x, y);
            var hero = new Vector2(heroX, heroY);
            Assert.That(arena.LaneLength(from, (hero - from).normalized), Is.EqualTo(0f), "The Charger is stuck");

            Assert.That(ChargerWayOut.TryPick(from, hero, Reach, MinLength, arena.LaneLength, out Vector2 direction), Is.True);
            AssertDegrees(direction, expectedDegrees);
        }

        [Test]
        public void NeverPicksAChargeShorterThanTheMinimum()
        {
            // Up is the only way with a clear path afterwards, but it is only half a unit long.
            var hero = new Vector2(5f, 0f);
            Func<Vector2, Vector2, float> laneLength = (from, direction) =>
                from == Vector2.zero ? Room(direction, (90f, 0.5f), (180f, 3f)) : from.x > -1f ? 100f : 0f;

            Assert.That(ChargerWayOut.TryPick(Vector2.zero, hero, Reach, MinLength, laneLength, out Vector2 picked), Is.True);
            AssertDegrees(picked, 180f);
        }

        [Test]
        public void NoClearPath_TakesTheChargeThatEndsClosestToTheHero()
        {
            // The ends are 4.2, 5.1 and 7.6 units from the hero; the shortest charge is not the closest end.
            var hero = new Vector2(3f, 1f);
            Func<Vector2, Vector2, float> laneLength = (from, direction) =>
                from == Vector2.zero ? Room(direction, (90f, 4f), (180f, 2f), (270f, 6f)) : 0f;

            Assert.That(ChargerWayOut.TryPick(Vector2.zero, hero, Reach, MinLength, laneLength, out Vector2 picked), Is.True);
            AssertDegrees(picked, 90f);
        }

        [Test]
        public void NoRoomAnywhere_PicksNothing()
        {
            Assert.That(ChargerWayOut.TryPick(Vector2.zero, Vector2.right * 5f, Reach, MinLength, (from, direction) => 0.9f, out _), Is.False);
        }

        [Test]
        public void SameSituation_SameChoice()
        {
            // Every way is equally short and has a clear path: the first one counts, which is to the right.
            Func<Vector2, Vector2, float> laneLength = (from, direction) => from == Vector2.zero ? 2f : 100f;

            Assert.That(ChargerWayOut.TryPick(Vector2.zero, Vector2.up * 9f, Reach, MinLength, laneLength, out Vector2 first), Is.True);
            Assert.That(ChargerWayOut.TryPick(Vector2.zero, Vector2.up * 9f, Reach, MinLength, laneLength, out Vector2 second), Is.True);
            AssertDegrees(first, 0f);
            Assert.That(second, Is.EqualTo(first));
        }

        [TestCase(ArenaLayout.A)]
        [TestCase(ArenaLayout.B)]
        [TestCase(ArenaLayout.C)]
        public void HeroStandingStill_IsReachedWithinEightCharges(ArenaLayout layout)
        {
            var arena = new Arena(layout);
            var failed = new List<string>();
            int waysOut = 0;
            foreach (Vector2 start in arena.FreePoints(5f, 4f))
            {
                foreach (Vector2 hero in arena.FreePoints(4.3f, 3.1f))
                {
                    int charges = Play(arena, start, hero, ref waysOut, out _);
                    if (charges == 0 || charges > 8)
                    {
                        failed.Add($"from {start} to {hero}");
                    }
                }
            }

            Assert.That(waysOut, Is.GreaterThan(100), "Enough Chargers were stuck for this test to mean something");
            Assert.That(failed, Is.Empty);
        }

        [TestCase(ArenaLayout.A)]
        [TestCase(ArenaLayout.B)]
        [TestCase(ArenaLayout.C)]
        public void HeroAgainstAPillar_IsAlwaysReached(ArenaLayout layout)
        {
            var arena = new Arena(layout);
            var failed = new List<string>();
            var hardlyMoved = new List<string>();
            int waysOut = 0;
            int played = 0;
            int withinEight = 0;
            foreach (Vector2 hero in arena.PointsTouchingPillars())
            {
                foreach (Vector2 start in arena.FreePoints(5f, 4f))
                {
                    int charges = Play(arena, start, hero, ref waysOut, out float shortest);
                    played++;
                    if (charges == 0)
                    {
                        failed.Add($"from {start} to {hero}");
                    }
                    else if (charges <= 8)
                    {
                        withinEight++;
                    }

                    if (shortest < 0.1f)
                    {
                        hardlyMoved.Add($"{shortest} from {start} to {hero}");
                    }
                }
            }

            Assert.That(played, Is.GreaterThan(1000));
            Assert.That(failed, Is.Empty, $"Not reached within {MostCharges} charges");
            Assert.That(hardlyMoved, Is.Empty, "Charges that do not visibly move");
            Assert.That(withinEight / (float)played, Is.GreaterThanOrEqualTo(0.95f), "Usually within 8 charges");
        }

        [Test]
        public void HeroAgainstAPillar_LayoutB_DoesNotGoBackAndForth()
        {
            int waysOut = 0;
            int charges = Play(new Arena(ArenaLayout.B), new Vector2(0f, 1f), new Vector2(-6.51f, 1.75f), ref waysOut, out _);
            Assert.That(charges, Is.InRange(1, MostCharges));
        }

        [Test]
        public void NoClearPath_DoesNotReturnToAVisitedSpot()
        {
            var hero = new Vector2(3f, 1f);
            Func<Vector2, Vector2, float> laneLength = (from, direction) =>
                from == Vector2.zero ? Room(direction, (90f, 4f), (180f, 2f), (270f, 6f)) : 0f;
            var visited = new List<Vector2>();

            // Closest to the hero first, then the next closest; when every end is used, it starts again.
            foreach (float expected in new[] { 90f, 180f, 270f, 90f, 180f })
            {
                Assert.That(ChargerWayOut.TryPick(Vector2.zero, hero, Reach, MinLength, laneLength, out Vector2 picked, visited), Is.True);
                AssertDegrees(picked, expected);
            }
        }

        [Test]
        public void NoClearPath_DoesNotReturnToWhereAWayOutStarted()
        {
            // Up from the start to (0, 4). From there, down ends closest to the hero, but half a unit from the start.
            var hero = new Vector2(3f, 1f);
            var start = Vector2.zero;
            var top = new Vector2(0f, 4f);
            Func<Vector2, Vector2, float> laneLength = (from, direction) =>
                from == start ? Room(direction, (90f, 4f)) : from == top ? Room(direction, (180f, 2f), (270f, 3.5f)) : 0f;
            var visited = new List<Vector2>();

            Assert.That(ChargerWayOut.TryPick(start, hero, Reach, MinLength, laneLength, out Vector2 picked, visited), Is.True);
            AssertDegrees(picked, 90f);
            Assert.That(ChargerWayOut.TryPick(top, hero, Reach, MinLength, laneLength, out picked, visited), Is.True);
            AssertDegrees(picked, 180f);

            // Remembering only where that way out ended would not be enough.
            Assert.That(ChargerWayOut.TryPick(top, hero, Reach, MinLength, laneLength, out picked, new List<Vector2> { top }), Is.True);
            AssertDegrees(picked, 270f);
        }

        [Test]
        public void ClearPath_ForgetsTheVisitedSpots()
        {
            // To the right there is a clear path, and it ends at a visited spot: it is taken all the same.
            Func<Vector2, Vector2, float> laneLength = (from, direction) =>
                from == Vector2.zero ? Room(direction, (0f, 3f), (180f, 2f)) : from.x > 0f ? 100f : 0f;
            var visited = new List<Vector2> { new Vector2(3f, 0f), new Vector2(-9f, 0f) };

            Assert.That(ChargerWayOut.TryPick(Vector2.zero, new Vector2(3f, 5f), Reach, MinLength, laneLength, out Vector2 picked, visited), Is.True);
            AssertDegrees(picked, 0f);
            Assert.That(visited, Is.Empty);
        }

        [TestCase(0f, 5f, true)]
        [TestCase(0.048f, 5f, true, Description = "A lane almost along the pillar's face")]
        [TestCase(0.099f, 5f, true)]
        [TestCase(0.11f, 5f, false, Description = "A little room is enough")]
        [TestCase(8f, 5f, false)]
        [TestCase(0.05f, 1.04f, false, Description = "That little charge reaches the hero")]
        [TestCase(0f, 0.8f, true, Description = "The hero is on top of it")]
        public void IsStuck_WithLessRoomThanATenthOfAUnit(float room, float distanceToHero, bool expected)
        {
            Assert.That(ChargerWayOut.IsStuck(room, distanceToHero, Reach), Is.EqualTo(expected));
        }

        /// <summary>
        /// Plays the charges at a hero who stands still. Returns the number of the charge that reaches the hero, or 0 if
        /// none of the first <see cref="MostCharges"/> does. <paramref name="shortest"/> is the shortest charge that did not.
        /// </summary>
        private static int Play(Arena arena, Vector2 charger, Vector2 hero, ref int waysOut, out float shortest)
        {
            var visited = new List<Vector2>();
            shortest = float.PositiveInfinity;
            for (int charge = 1; charge <= MostCharges; charge++)
            {
                float distance = (hero - charger).magnitude;
                if (distance <= Reach)
                {
                    return charge;
                }

                Vector2 direction = (hero - charger) / distance;
                float length = arena.LaneLength(charger, direction);
                if (length >= distance - Reach)
                {
                    return charge;
                }

                if (ChargerWayOut.IsStuck(length, distance, Reach))
                {
                    waysOut++;
                    if (!ChargerWayOut.TryPick(charger, hero, Reach, MinLength, arena.LaneLength, out direction, visited))
                    {
                        return 0;
                    }

                    length = arena.LaneLength(charger, direction);
                }

                shortest = Mathf.Min(shortest, length);
                charger += direction * length;
            }

            return 0;
        }

        private static float Room(Vector2 direction, params (float degrees, float length)[] open)
        {
            foreach ((float degrees, float length) in open)
            {
                if (Vector2.Angle(direction, Direction(degrees)) < 0.1f)
                {
                    return length;
                }
            }

            return 0f;
        }

        private static Vector2 Direction(float degrees) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        private static void AssertDegrees(Vector2 direction, float expected)
        {
            Assert.That(direction.magnitude, Is.EqualTo(1f).Within(0.0001f), "Unit vector");
            float degrees = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Assert.That(Mathf.DeltaAngle(degrees, expected), Is.EqualTo(0f).Within(0.01f), $"Picked {degrees} degrees");
        }

        /// <summary>F05's 32 × 18 arena with 2 × 2 pillars, for a circle the size of a Charger.</summary>
        private sealed class Arena
        {
            private const float Skin = 0.01f;
            private const float Touching = 0.02f;

            private readonly ArenaPoint[] pillars;

            public Arena(ArenaLayout layout)
            {
                pillars = SpecArena.Layout(layout);
            }

            /// <summary>How far the circle can go before it touches something; 0 if it already touches it and heads into it.</summary>
            public float LaneLength(Vector2 from, Vector2 direction)
            {
                float travelled = 0f;
                float gap = Gap(from);
                if (gap < Touching)
                {
                    if (Gap(from + (direction * Touching)) < gap - 0.000001f)
                    {
                        return 0f;
                    }

                    travelled = 0.03f;
                }

                for (int i = 0; i < 500; i++)
                {
                    gap = Gap(from + (direction * travelled));
                    if (gap < 0.001f)
                    {
                        break;
                    }

                    travelled += gap;
                }

                return Mathf.Max(0f, travelled - Skin);
            }

            public IEnumerable<Vector2> FreePoints(float stepX, float stepY)
            {
                for (float x = -15.4f; x <= 15.4f; x += stepX)
                {
                    for (float y = -8.4f; y <= 8.4f; y += stepY)
                    {
                        var point = new Vector2(x, y);
                        if (Gap(point) > Touching)
                        {
                            yield return point;
                        }
                    }
                }
            }

            /// <summary>Where a hero stands against a pillar: four spots along each of its sides.</summary>
            public IEnumerable<Vector2> PointsTouchingPillars()
            {
                const float Side = 1.51f;
                foreach (ArenaPoint pillar in pillars)
                {
                    var centre = new Vector2(pillar.X, pillar.Y);
                    for (float along = -0.75f; along <= 0.75f; along += 0.5f)
                    {
                        yield return centre + new Vector2(Side, along);
                        yield return centre + new Vector2(-Side, along);
                        yield return centre + new Vector2(along, Side);
                        yield return centre + new Vector2(along, -Side);
                    }
                }
            }

            private float Gap(Vector2 centre)
            {
                float nearest = Mathf.Min(16f - Mathf.Abs(centre.x), 9f - Mathf.Abs(centre.y));
                foreach (ArenaPoint pillar in pillars)
                {
                    float x = Mathf.Abs(centre.x - pillar.X) - 1f;
                    float y = Mathf.Abs(centre.y - pillar.Y) - 1f;
                    float outside = new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude;
                    nearest = Mathf.Min(nearest, outside + Mathf.Min(Mathf.Max(x, y), 0f));
                }

                return nearest - Radius;
            }
        }
    }
}
