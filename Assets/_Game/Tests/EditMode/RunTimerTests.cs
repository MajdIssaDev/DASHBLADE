using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>The Run Time readout's rule (run-length fix, criteria 1–3): counts game time, frozen for good once stopped.</summary>
    public sealed class RunTimerTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void StartsAtZero_AndRunning()
        {
            var timer = new RunTimer();
            Assert.That(timer.Elapsed, Is.EqualTo(0f));
            Assert.That(timer.IsRunning, Is.True);
        }

        [Test]
        public void Step_AddsGameTime()
        {
            var timer = new RunTimer();
            timer.Step(0.5f);
            timer.Step(0.25f);
            Assert.That(timer.Elapsed, Is.EqualTo(0.75f).Within(Tolerance));
        }

        [Test]
        public void Step_IgnoresZeroAndNegative()
        {
            var timer = new RunTimer();
            timer.Step(0f);
            timer.Step(-1f);
            Assert.That(timer.Elapsed, Is.EqualTo(0f));

            // Still counting afterwards.
            timer.Step(0.5f);
            Assert.That(timer.Elapsed, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Stop_FreezesElapsed()
        {
            var timer = new RunTimer();
            timer.Step(2f);
            timer.Stop();
            timer.Step(3f);
            Assert.That(timer.Elapsed, Is.EqualTo(2f).Within(Tolerance));
            Assert.That(timer.IsRunning, Is.False);
        }

        [Test]
        public void Stop_Twice_KeepsTheFirstValue()
        {
            var timer = new RunTimer();
            timer.Step(1f);
            timer.Stop();
            timer.Step(1f);
            timer.Stop();
            Assert.That(timer.Elapsed, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(timer.IsRunning, Is.False);
        }

        [Test]
        public void SixHundredStepsOfOneSixtieth_ReadTen()
        {
            var timer = new RunTimer();
            for (int i = 0; i < 600; i++)
            {
                timer.Step(1f / 60f);
            }

            Assert.That(timer.Elapsed, Is.EqualTo(10f).Within(0.001f));
        }
    }
}
