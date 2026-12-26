using System;

namespace Dashblade.Audio
{
    /// <summary>
    /// How loud the combat music is, from 0 to 1 of its own volume (F08d): full while playing, lower while paused, and
    /// silent soon after the run ends, for good. Plain C#; it is ticked in real seconds, because game time stands still
    /// in pause and on the ending panel.
    /// </summary>
    public sealed class MusicLevel
    {
        private readonly float pausedLevel;
        private readonly float changeTime;
        private readonly float fadeOutTime;

        private float target = 1f;
        private float speed;
        private bool ended;

        /// <param name="pausedLevel">The level while paused, 0 to 1.</param>
        /// <param name="changeTime">Seconds from full to the paused level, and back.</param>
        /// <param name="fadeOutTime">Seconds from the end of the run to silence.</param>
        public MusicLevel(float pausedLevel, float changeTime, float fadeOutTime)
        {
            this.pausedLevel = Math.Max(0f, Math.Min(1f, pausedLevel));
            this.changeTime = changeTime;
            this.fadeOutTime = fadeOutTime;
        }

        public float Level { get; private set; } = 1f;

        /// <summary>True once the run has ended and the music has faded out.</summary>
        public bool IsOver => ended && Level <= 0f;

        public void SetPaused(bool paused)
        {
            if (!ended)
            {
                MoveTo(paused ? pausedLevel : 1f, 1f - pausedLevel, changeTime);
            }
        }

        public void EndRun()
        {
            if (!ended)
            {
                ended = true;
                MoveTo(0f, Level, fadeOutTime);
            }
        }

        public void Tick(float realSeconds)
        {
            float step = speed * Math.Max(0f, realSeconds);
            Level = Math.Abs(target - Level) <= step ? target : Level + Math.Sign(target - Level) * step;
        }

        private void MoveTo(float level, float distance, float time)
        {
            target = level;
            speed = time > 0f ? distance / time : float.MaxValue;
        }
    }
}
