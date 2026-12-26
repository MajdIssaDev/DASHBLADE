using Dashblade.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F12: the dash is slower while the hero overlaps a body it killed. Where it ends stays the same.</summary>
    public sealed class DashDragTests
    {
        private const float Distance = 5f;
        private const float Duration = 0.15f;
        private const float Third = 1f / 3f;
        private const float Tolerance = 0.0001f;

        [Test]
        public void OneBody_TakesThreeTimesAsLongOverIt()
        {
            DashRules rules = Started(Third);
            rules.AddBody(2f, 4f, foundByThisStep: false);

            rules.Tick(0.06f);
            Assert.That(rules.Travelled, Is.EqualTo(2f).Within(Tolerance), "full speed up to the body");
            rules.Tick(0.09f);
            Assert.That(rules.Travelled, Is.EqualTo(3f).Within(Tolerance), "a third of the speed over it");
            Assert.That(rules.IsDashComplete, Is.False);
            rules.Tick(0.105f);
            Assert.That(rules.Travelled, Is.EqualTo(4.5f).Within(Tolerance), "full speed again from the exact edge on");
            Assert.That(rules.IsDashComplete, Is.False);
            rules.Tick(0.015f);
            Assert.That(rules.IsDashComplete, Is.True, "0.27 s");
            Assert.That(rules.Travelled, Is.EqualTo(Distance).Within(Tolerance));
        }

        [Test]
        public void TwoOverlappingBodies_AreNotSlowerThanOne()
        {
            DashRules rules = Started(Third);
            rules.AddBody(1.5f, 3.5f, foundByThisStep: false);
            rules.AddBody(3f, 5f, foundByThisStep: false);

            rules.Tick(0.045f);
            Assert.That(rules.Travelled, Is.EqualTo(1.5f).Within(Tolerance));
            rules.Tick(0.18f);
            Assert.That(rules.Travelled, Is.EqualTo(3.5f).Within(Tolerance), "also a third where both bodies are");
            rules.Tick(0.13f);
            Assert.That(rules.IsDashComplete, Is.False, "0.355 s");
            rules.Tick(0.005f);
            Assert.That(rules.IsDashComplete, Is.True, "0.36 s");
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void SameTimeAndEnd_AtEveryFrameRate(int framesPerSecond)
        {
            float frame = 1f / framesPerSecond;
            DashRules rules = Started(Third);
            bool found = false;
            while (!rules.IsDashComplete)
            {
                rules.Tick(frame);
                if (!found && rules.Travelled >= 2f)
                {
                    // As in the game: the kill is found after the step that reached the body.
                    found = true;
                    rules.AddBody(2f, 4f, foundByThisStep: true);
                }
            }

            Assert.That(rules.Elapsed, Is.GreaterThanOrEqualTo(0.27f - Tolerance).And.LessThan(0.27f + frame));
            Assert.That(rules.Travelled, Is.EqualTo(Distance));
        }

        [Test]
        public void FrameThatFindsTheKill_IsWorkedOutAgain()
        {
            DashRules rules = Started(Third);
            rules.Tick(0.03f);
            rules.Tick(0.06f);
            Assert.That(rules.Travelled, Is.EqualTo(3f).Within(Tolerance));

            rules.AddBody(2f, 4f, foundByThisStep: true);
            Assert.That(rules.Travelled, Is.EqualTo(2f + Third).Within(Tolerance), "0.03 s of this step were over the body");

            rules.AddBody(1f, 2f, foundByThisStep: true);
            Assert.That(rules.Travelled, Is.EqualTo(1f + 2f * Third).Within(Tolerance), "a second body in the same step");
            Assert.That(rules.Elapsed, Is.EqualTo(0.09f).Within(Tolerance), "time itself does not go back");
        }

        [Test]
        public void StrikeFromOutside_NeverMovesTheHeroBack()
        {
            DashRules rules = Started(Third);
            rules.Tick(0.09f);
            float before = rules.Travelled;

            rules.AddBody(2f, 4f, foundByThisStep: false);
            Assert.That(rules.Travelled, Is.EqualTo(before));

            rules.Tick(0.09f);
            Assert.That(rules.Travelled, Is.EqualTo(4f).Within(Tolerance), "the rest of the body is slow");
        }

        [Test]
        public void EdgeHit_HasAShorterStretch_OrNone()
        {
            Assert.That(StretchBeside(0f), Is.EqualTo(2f).Within(Tolerance), "head on");
            Assert.That(StretchBeside(0.8f), Is.EqualTo(1.2f).Within(Tolerance), "0.8 units beside the path");
            Assert.That(StretchBeside(1.1f), Is.EqualTo(0f), "the hit circle touches it, the bodies never overlap");
        }

        [Test]
        public void DashEndingInsideABody_StopsAtTheSamePoint()
        {
            DashRules rules = Started(Third);
            rules.AddBody(4f, 6f, foundByThisStep: false);

            rules.Tick(0.12f);
            Assert.That(rules.Travelled, Is.EqualTo(4f).Within(Tolerance));
            rules.Tick(0.085f);
            Assert.That(rules.IsDashComplete, Is.False, "0.205 s");
            rules.Tick(0.005f);
            Assert.That(rules.IsDashComplete, Is.True, "0.21 s");
            Assert.That(rules.Travelled, Is.EqualTo(Distance).Within(Tolerance));

            // The body reaches on for one more unit, the dash does not.
            rules.Tick(0.1f);
            Assert.That(rules.Travelled, Is.EqualTo(Distance));
        }

        [Test]
        public void NoBody_ChangesNothing()
        {
            DashRules rules = Started(Third);
            AssertPlainDash(rules);

            // Nor does a body killed by the dash before.
            rules = Started(Third);
            rules.AddBody(2f, 4f, foundByThisStep: false);
            rules.RegisterKill();
            rules.Tick(1f);
            rules.EndDash(1f);
            Assert.That(rules.TryStartDash(Distance, Duration, Third), Is.True);
            AssertPlainDash(rules);
        }

        [Test]
        public void FactorOne_ChangesNothing()
        {
            DashRules rules = Started(1f);
            rules.AddBody(2f, 4f, foundByThisStep: false);
            AssertPlainDash(rules);
        }

        private static DashRules Started(float speedOverBody)
        {
            var rules = new DashRules();
            rules.TryStartDash(Distance, Duration, speedOverBody);
            return rules;
        }

        /// <summary>Exactly the constant speed from before F12, without a tolerance.</summary>
        private static void AssertPlainDash(DashRules rules)
        {
            float elapsed = 0f;
            for (int i = 0; i < 9; i++)
            {
                rules.Tick(1f / 60f);
                elapsed += 1f / 60f;
                Assert.That(rules.Travelled, Is.EqualTo(Distance * Mathf.Min(1f, elapsed / Duration)), $"frame {i + 1}");
            }

            Assert.That(rules.IsDashComplete, Is.True);
        }

        /// <summary>Length of the overlap with a body whose centre is that far beside the path (both 1 unit wide).</summary>
        private static float StretchBeside(float offset)
        {
            var centre = new Vector2(2f, 2f + offset);
            if (!BodyOverlap.TryGetStretch(new Vector2(-1f, 2f), Vector2.right, centre, 1f, out float from, out float to))
            {
                return 0f;
            }

            Assert.That((from + to) * 0.5f, Is.EqualTo(3f).Within(Tolerance), "centred on the body");
            return to - from;
        }
    }
}
