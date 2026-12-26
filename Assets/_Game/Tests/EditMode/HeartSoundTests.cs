using Dashblade.Audio;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08d: losing a heart is heard once, the last one differently, and refilled hearts not at all.</summary>
    public sealed class HeartSoundTests
    {
        [TestCase(3, 2)]
        [TestCase(2, 1)]
        public void LosingAHeart_IsHurt(int before, int after)
        {
            Assert.That(HeartSound.For(before, after), Is.EqualTo(SoundId.PlayerHurt));
        }

        [TestCase(1, 0)]
        [TestCase(3, 0)]
        public void LosingTheLast_IsOnlyDefeated(int before, int after)
        {
            Assert.That(HeartSound.For(before, after), Is.EqualTo(SoundId.PlayerDefeated));
        }

        [TestCase(1, 3)]
        [TestCase(3, 3)]
        public void Refill_IsSilent(int before, int after)
        {
            Assert.That(HeartSound.For(before, after), Is.Null);
        }
    }
}
