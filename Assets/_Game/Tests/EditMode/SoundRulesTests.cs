using Dashblade.Audio;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08d criteria 4 to 6: random pitch, left and right, and several sounds at once.</summary>
    public sealed class SoundRulesTests
    {
        private const float Tolerance = 0.0001f;

        [TestCase(0f, 0.92f)]
        [TestCase(0.25f, 0.96f)]
        [TestCase(0.5f, 1f)]
        [TestCase(1f, 1.08f)]
        public void Pitch_StaysWithinEightPercent(float random, float expected)
        {
            Assert.That(SoundRules.PitchFor(random, true, 0.08f), Is.EqualTo(expected).Within(Tolerance));
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(1f)]
        public void Pitch_IsFixed_WhenItMustNotVary(float random)
        {
            Assert.That(SoundRules.PitchFor(random, false, 0.08f), Is.EqualTo(1f));
        }

        [TestCase(-16f, -0.5f)]
        [TestCase(0f, 0f)]
        [TestCase(8f, 0.25f)]
        [TestCase(16f, 0.5f)]
        public void Pan_IsHalfAtTheSideWalls_AndZeroInTheMiddle(float x, float expected)
        {
            Assert.That(SoundRules.PanFor(x, 16f, 0.5f), Is.EqualTo(expected).Within(Tolerance));
        }

        [TestCase(-40f, 16f, -0.5f)]
        [TestCase(40f, 16f, 0.5f)]
        [TestCase(5f, 0f, 0f)]
        public void Pan_NeverExceedsTheLimit_OutsideTheArena(float x, float halfWidth, float expected)
        {
            Assert.That(SoundRules.PanFor(x, halfWidth, 0.5f), Is.EqualTo(expected).Within(Tolerance));
        }

        [TestCase(1, 0.7f)]
        [TestCase(3, 0.7f / 3f)]
        [TestCase(5, 0.14f)]
        public void SameFrame_SharesTheVolumeOfOne(int together, float expected)
        {
            Assert.That(SoundRules.VolumeFor(0.7f, together), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Voice_IsAFreeOne()
        {
            Assert.That(SoundRules.PickVoice(new[] { true, false, false }, new[] { 1, 9, 0 }), Is.EqualTo(1));
        }

        [Test]
        public void FullPool_GivesUpTheOldest()
        {
            Assert.That(SoundRules.PickVoice(new[] { true, true, true }, new[] { 7, 5, 6 }), Is.EqualTo(1));
        }
    }
}
