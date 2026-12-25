using Dashblade.Enemies;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: a warning appears and disappears softly.</summary>
    public sealed class WarningFadeTests
    {
        private const float FadeTime = 0.15f;

        [Test]
        public void Shown_RisesToFull_InTheFadeTime()
        {
            var fade = new WarningFade();
            Assert.That(fade.Opacity, Is.EqualTo(0f));
            fade.Step(true, 0.075f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(0.5f).Within(0.0001f));
            fade.Step(true, 0.075f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(1f).Within(0.0001f));
            fade.Step(true, 1f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(1f));
        }

        [Test]
        public void Hidden_FallsToNothing_InTheFadeTime()
        {
            var fade = new WarningFade();
            fade.Step(true, 1f, FadeTime);
            fade.Step(false, 0.075f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(0.5f).Within(0.0001f));
            fade.Step(false, 1f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(0f));
        }

        [Test]
        public void Paused_StaysAsItIs()
        {
            var fade = new WarningFade();
            fade.Step(true, 0.075f, FadeTime);
            fade.Step(true, 0f, FadeTime);
            fade.Step(false, 0f, FadeTime);
            Assert.That(fade.Opacity, Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void ZeroFadeTime_SwitchesAtOnce()
        {
            var fade = new WarningFade();
            fade.Step(true, 0.01f, 0f);
            Assert.That(fade.Opacity, Is.EqualTo(1f));
            fade.Step(false, 0.01f, 0f);
            Assert.That(fade.Opacity, Is.EqualTo(0f));
        }
    }
}
