namespace Dashblade.Waves
{
    /// <summary>
    /// The run's Run Time readout (run-length fix): game time counted while the run is being played, frozen for good
    /// once the run ends. The wrapper steps it every frame with the game time <c>RunClock</c> returns, so loading the
    /// scene and the Esc pause (Time.timeScale = 0) are never counted, and stops it at Victory or Defeat.
    /// </summary>
    public sealed class RunTimer
    {
        // Summed in double so thousands of small frame steps over a four-minute run do not drift.
        private double elapsed;

        /// <summary>Seconds of game time counted so far: 0 at the start, frozen once <see cref="Stop"/> is called.</summary>
        public float Elapsed => (float)elapsed;

        /// <summary>True until <see cref="Stop"/> is called; afterwards steps no longer count.</summary>
        public bool IsRunning { get; private set; } = true;

        /// <summary>Adds one frame's game time. Steps of 0 or less, and every step after <see cref="Stop"/>, are ignored.</summary>
        public void Step(float deltaTime)
        {
            if (!IsRunning || !(deltaTime > 0f))
            {
                return;
            }

            elapsed += deltaTime;
        }

        /// <summary>Freezes <see cref="Elapsed"/> for good. Calling it again changes nothing.</summary>
        public void Stop()
        {
            IsRunning = false;
        }
    }
}
