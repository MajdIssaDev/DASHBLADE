using Dashblade.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F09: a kill's ring grows from Start Width to End Width while fading out over Time; shots get no ring.</summary>
    public sealed class ShockwaveTimelineTests
    {
        private const float Time = 0.25f;
        private const float StartWidth = 1f;
        private const float EndWidth = 3f;
        private const float Tolerance = 0.0001f;

        private static ShockwaveTimeline Timeline()
        {
            return new ShockwaveTimeline(Time, StartWidth, EndWidth);
        }

        [Test]
        public void Width_StartsAtStartWidth()
        {
            Assert.That(Timeline().Width(0f), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Width_GrowsLinearly()
        {
            Assert.That(Timeline().Width(0.125f), Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void Width_StopsAtEndWidth()
        {
            ShockwaveTimeline timeline = Timeline();
            Assert.That(timeline.Width(0.25f), Is.EqualTo(3f).Within(Tolerance));
            Assert.That(timeline.Width(0.5f), Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Alpha_FadesFromOneToZero()
        {
            ShockwaveTimeline timeline = Timeline();
            Assert.That(timeline.Alpha(0f), Is.EqualTo(1f).Within(Tolerance));
            Assert.That(timeline.Alpha(0.125f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timeline.Alpha(0.25f), Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void IsFinished_AtShockwaveTime()
        {
            ShockwaveTimeline timeline = Timeline();
            Assert.That(timeline.IsFinished(0.24f), Is.False);
            Assert.That(timeline.IsFinished(0.25f), Is.True);
        }

        [Test]
        public void FifteenFramesOfOneSixtieth_FinishTheRing()
        {
            ShockwaveTimeline timeline = Timeline();
            float elapsed = 0f;
            for (int i = 0; i < 14; i++)
            {
                elapsed += 1f / 60f;
            }

            Assert.That(timeline.IsFinished(elapsed), Is.False);
            elapsed += 1f / 60f;
            Assert.That(timeline.IsFinished(elapsed), Is.True);
        }

        [Test]
        public void Colour_KeepsRgb_ScalesAlpha()
        {
            Color colour = Timeline().Colour(0.125f, Color.white);
            Assert.That(colour.r, Is.EqualTo(1f).Within(Tolerance), "r");
            Assert.That(colour.g, Is.EqualTo(1f).Within(Tolerance), "g");
            Assert.That(colour.b, Is.EqualTo(1f).Within(Tolerance), "b");
            Assert.That(colour.a, Is.EqualTo(0.5f).Within(Tolerance), "a");
        }

        [Test]
        public void ForTarget_Kill_HasRing()
        {
            Assert.That(ShockwaveTimeline.ForTarget(countsAsKill: true, Time, StartWidth, EndWidth).HasRing, Is.True);
        }

        [Test]
        public void ForTarget_NonKill_HasNoRing()
        {
            ShockwaveTimeline timeline = ShockwaveTimeline.ForTarget(countsAsKill: false, Time, StartWidth, EndWidth);
            Assert.That(timeline.HasRing, Is.False);
            Assert.That(timeline.IsFinished(0f), Is.True);
        }

        [Test]
        public void ZeroTime_HasNoRing()
        {
            var timeline = new ShockwaveTimeline(0f, StartWidth, EndWidth);
            Assert.That(timeline.HasRing, Is.False);
            Assert.That(timeline.IsFinished(0f), Is.True);
        }
    }
}
