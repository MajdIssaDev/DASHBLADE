using Dashblade.Combat;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F12: a click in the last tenth of a second of a dash with a kill starts the next dash.</summary>
    public sealed class EarlyClickTests
    {
        private const float Window = 0.1f;

        [Test]
        public void ClickInTheLastTenth_CountsAfterAKill()
        {
            Assert.That(PressedBeforeTheEnd(0.09f).TryTake(killed: true, Window), Is.True, "0.09 s before the end");
            Assert.That(PressedBeforeTheEnd(0f).TryTake(killed: true, Window), Is.True, "on the frame that ends the dash");
        }

        [Test]
        public void ClickCountsOnlyOnce()
        {
            EarlyClick click = PressedBeforeTheEnd(0.05f);
            click.Press();
            Assert.That(click.TryTake(killed: true, Window), Is.True, "two clicks, one dash");
            Assert.That(click.TryTake(killed: true, Window), Is.False, "already used");
        }

        [Test]
        public void ClickEarlierThanThat_IsForgotten()
        {
            Assert.That(PressedBeforeTheEnd(0.11f).TryTake(killed: true, Window), Is.False);
        }

        [Test]
        public void WithoutAKill_NothingIsRemembered()
        {
            EarlyClick click = PressedBeforeTheEnd(0.05f);
            Assert.That(click.TryTake(killed: false, Window), Is.False);
            Assert.That(click.TryTake(killed: true, Window), Is.False, "nor is it kept for a later dash");
        }

        [Test]
        public void Forget_DropsTheClick()
        {
            EarlyClick click = PressedBeforeTheEnd(0.05f);
            click.Forget();
            Assert.That(click.TryTake(killed: true, Window), Is.False);
        }

        [Test]
        public void TimeZero_NeverRemembers()
        {
            Assert.That(PressedBeforeTheEnd(0f).TryTake(killed: true, 0f), Is.False);
        }

        private static EarlyClick PressedBeforeTheEnd(float seconds)
        {
            var click = new EarlyClick();
            click.Tick(0.1f);
            click.Press();
            click.Tick(seconds * 0.5f);
            click.Tick(seconds * 0.5f);
            return click;
        }
    }
}
