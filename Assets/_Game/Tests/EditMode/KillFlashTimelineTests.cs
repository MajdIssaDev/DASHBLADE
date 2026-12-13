using Dashblade.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F09: a killed enemy flashes for Flash Time, then fades over Fade Time; shots never flash.</summary>
    public sealed class KillFlashTimelineTests
    {
        private const float FlashTime = 0.1f;
        private const float FadeTime = 0.3f;
        private const float Tolerance = 0.0001f;

        private static readonly Color Alive = new Color(0.8f, 0.15f, 0.15f, 1f);
        private static readonly Color Flash = Color.white;

        private static KillFlashTimeline Timeline()
        {
            return new KillFlashTimeline(FlashTime, FadeTime);
        }

        private static void AssertColour(Color actual, Color expected)
        {
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(Tolerance), "r");
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(Tolerance), "g");
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(Tolerance), "b");
            Assert.That(actual.a, Is.EqualTo(expected.a).Within(Tolerance), "a");
        }

        [Test]
        public void IsFlashing_FromHitUntilFlashTime()
        {
            KillFlashTimeline timeline = Timeline();
            Assert.That(timeline.IsFlashing(0f), Is.True);
            Assert.That(timeline.IsFlashing(0.099f), Is.True);
            Assert.That(timeline.IsFlashing(0.1f), Is.False);
        }

        [Test]
        public void FadeAlpha_IsOneDuringFlash()
        {
            Assert.That(Timeline().FadeAlpha(0.05f), Is.EqualTo(1f));
        }

        [Test]
        public void FadeAlpha_FallsOverFadeTimeAfterFlash()
        {
            KillFlashTimeline timeline = Timeline();
            Assert.That(timeline.FadeAlpha(0.1f), Is.EqualTo(1f).Within(Tolerance));
            Assert.That(timeline.FadeAlpha(0.25f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timeline.FadeAlpha(0.4f), Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void IsFinished_AtFlashPlusFade()
        {
            KillFlashTimeline timeline = Timeline();
            Assert.That(timeline.IsFinished(0.39f), Is.False);
            Assert.That(timeline.IsFinished(0.4f), Is.True);
        }

        [Test]
        public void TwentyFourFramesOfOneSixtieth_FinishFlashAndFade()
        {
            KillFlashTimeline timeline = Timeline();
            float elapsed = 0f;
            for (int i = 0; i < 23; i++)
            {
                elapsed += 1f / 60f;
            }

            Assert.That(timeline.IsFinished(elapsed), Is.False);
            elapsed += 1f / 60f;
            Assert.That(timeline.IsFinished(elapsed), Is.True);
        }

        [Test]
        public void FiveFramesOfOneFiftieth_FlashEndsAfterFive()
        {
            // Five summed float steps of 1/50 come to 0.09999999, just under 0.1: the flash must still end
            // after the fifth frame instead of showing white for a sixth.
            KillFlashTimeline timeline = Timeline();
            float elapsed = 0f;
            for (int i = 0; i < 4; i++)
            {
                elapsed += 1f / 50f;
            }

            Assert.That(timeline.IsFlashing(elapsed), Is.True);
            elapsed += 1f / 50f;
            Assert.That(timeline.IsFlashing(elapsed), Is.False);
        }

        [Test]
        public void SixFramesOfOneSixtieth_FlashForSixFrames()
        {
            // At 60 fps the flash covers six frames, not seven. (Six float steps of 1/60 sum to exactly 0.1f, so this
            // test alone does not depend on the rounding allowance; the 1/50 test does.)
            KillFlashTimeline timeline = Timeline();
            float elapsed = 0f;
            for (int i = 0; i < 5; i++)
            {
                elapsed += 1f / 60f;
            }

            Assert.That(timeline.IsFlashing(elapsed), Is.True);
            elapsed += 1f / 60f;
            Assert.That(timeline.IsFlashing(elapsed), Is.False);
        }

        [Test]
        public void ForTarget_NonKill_HasNoFlash()
        {
            KillFlashTimeline timeline = KillFlashTimeline.ForTarget(countsAsKill: false, FlashTime, FadeTime);
            Assert.That(timeline.IsFlashing(0f), Is.False);
            Assert.That(timeline.IsFlashing(0.05f), Is.False);
            Assert.That(timeline.FadeAlpha(0.15f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timeline.IsFinished(0.3f), Is.True);
        }

        [Test]
        public void ForTarget_Kill_UsesFlashTime()
        {
            KillFlashTimeline timeline = KillFlashTimeline.ForTarget(countsAsKill: true, FlashTime, FadeTime);
            Assert.That(timeline.IsFlashing(0.05f), Is.True);
        }

        [Test]
        public void ZeroFlashTime_SameAsPlainFade()
        {
            var timeline = new KillFlashTimeline(0f, FadeTime);
            Assert.That(timeline.IsFlashing(0f), Is.False);
            Assert.That(timeline.FadeAlpha(0.15f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timeline.IsFinished(0.3f), Is.True);
        }

        [Test]
        public void SpriteColour_IsFlashColourDuringFlash()
        {
            AssertColour(Timeline().SpriteColour(0.05f, Alive, Flash), Color.white);
        }

        [Test]
        public void SpriteColour_IsAliveColourFadingAfterFlash()
        {
            AssertColour(Timeline().SpriteColour(0.25f, Alive, Flash), new Color(0.8f, 0.15f, 0.15f, 0.5f));
        }
    }
}
