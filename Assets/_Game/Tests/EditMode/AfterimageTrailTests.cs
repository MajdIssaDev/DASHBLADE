using Dashblade.Combat;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: a dash leaves one afterimage where it starts and one for every further unit it starts.</summary>
    public sealed class AfterimageTrailTests
    {
        private const float Spacing = 1f;

        [Test]
        public void FullDash_LeavesFive()
        {
            Assert.That(AfterimageTrail.DueCount(5f, Spacing), Is.EqualTo(5));
        }

        [Test]
        public void ShortDash_LeavesOnePerStartedUnit()
        {
            Assert.That(AfterimageTrail.DueCount(2.4f, Spacing), Is.EqualTo(3));
        }

        [Test]
        public void BlockedDash_LeavesNone()
        {
            Assert.That(AfterimageTrail.DueCount(0f, Spacing), Is.EqualTo(0));
        }

        [Test]
        public void BigFrameStep_SkipsNone()
        {
            // The count before and after one long frame: the copies at 1, 2 and 3 units are due together.
            Assert.That(AfterimageTrail.DueCount(0.4f, Spacing), Is.EqualTo(1));
            Assert.That(AfterimageTrail.DueCount(3.2f, Spacing), Is.EqualTo(4));
        }

        [Test]
        public void ZeroSpacing_LeavesNone()
        {
            Assert.That(AfterimageTrail.DueCount(5f, 0f), Is.EqualTo(0));
        }
    }
}
