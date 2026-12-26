using Dashblade.Audio;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08d criteria 9 and 10: 30% while paused within 0.2 s, silent 0.5 s after the end of the run.</summary>
    public sealed class MusicLevelTests
    {
        private const float Tolerance = 0.0001f;

        private MusicLevel music;

        [SetUp]
        public void NewRun()
        {
            music = new MusicLevel(0.3f, 0.2f, 0.5f);
        }

        [Test]
        public void Starts_AtFullVolume()
        {
            Assert.That(music.Level, Is.EqualTo(1f));
            music.Tick(1f);
            Assert.That(music.Level, Is.EqualTo(1f));
            Assert.That(music.IsOver, Is.False);
        }

        [Test]
        public void Pause_GoesToThirtyPercent_InPointTwoSeconds()
        {
            music.SetPaused(true);
            music.Tick(0.1f);
            Assert.That(music.Level, Is.EqualTo(0.65f).Within(Tolerance), "Half way");
            music.Tick(0.1f);
            Assert.That(music.Level, Is.EqualTo(0.3f).Within(Tolerance));
            music.Tick(5f);
            Assert.That(music.Level, Is.EqualTo(0.3f).Within(Tolerance), "Stays there");
        }

        [Test]
        public void Resume_ComesBack()
        {
            music.SetPaused(true);
            music.Tick(1f);
            music.SetPaused(false);
            music.Tick(0.1f);
            Assert.That(music.Level, Is.EqualTo(0.65f).Within(Tolerance), "Half way");
            music.Tick(0.1f);
            Assert.That(music.Level, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void RunOver_IsSilentAfterHalfASecond()
        {
            music.EndRun();
            music.Tick(0.25f);
            Assert.That(music.Level, Is.EqualTo(0.5f).Within(Tolerance), "Half way");
            Assert.That(music.IsOver, Is.False);
            music.Tick(0.25f);
            Assert.That(music.Level, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(music.IsOver, Is.True);
        }

        [Test]
        public void RunOver_CannotBeUndone()
        {
            music.EndRun();
            music.Tick(0.4f);
            music.SetPaused(true);
            music.SetPaused(false);
            music.EndRun();
            music.Tick(0.1f);
            Assert.That(music.Level, Is.EqualTo(0f).Within(Tolerance));
            music.Tick(3f);
            Assert.That(music.IsOver, Is.True);
        }

        [Test]
        public void TimesOfZero_ChangeAtOnce()
        {
            var instant = new MusicLevel(0.3f, 0f, 0f);
            instant.SetPaused(true);
            instant.Tick(0.01f);
            Assert.That(instant.Level, Is.EqualTo(0.3f).Within(Tolerance));
            instant.EndRun();
            instant.Tick(0.01f);
            Assert.That(instant.IsOver, Is.True);
        }
    }
}
