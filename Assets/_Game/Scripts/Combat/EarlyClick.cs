namespace Dashblade.Combat
{
    /// <summary>
    /// Remembers a left-click made during a dash (F12), so a click just before the end of a dash with a kill still starts
    /// the next one. Only the last click counts, and only once. Time is game time passed in through <see cref="Tick"/>.
    /// </summary>
    public sealed class EarlyClick
    {
        // As in DashRules: summed frame times drift slightly, so a click exactly at the edge still counts.
        private const float TimeEpsilon = 1e-5f;

        private bool pressed;
        private float sincePress;

        /// <summary>A click during the dash, now. It replaces an earlier one.</summary>
        public void Press()
        {
            pressed = true;
            sincePress = 0f;
        }

        /// <summary>Advances game time. Steps of 0 or less are ignored.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f)
            {
                sincePress += deltaTime;
            }
        }

        /// <summary>Drops a remembered click.</summary>
        public void Forget()
        {
            pressed = false;
        }

        /// <summary>
        /// Call when the dash ends. True if it killed an enemy (<paramref name="killed"/>) and the last click was at most
        /// <paramref name="window"/> seconds ago; a window of 0 never remembers. The click is gone afterwards, either way.
        /// </summary>
        public bool TryTake(bool killed, float window)
        {
            bool taken = pressed && killed && window > 0f && sincePress <= window + TimeEpsilon;
            Forget();
            return taken;
        }
    }
}
