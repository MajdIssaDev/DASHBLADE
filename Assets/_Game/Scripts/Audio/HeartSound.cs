namespace Dashblade.Audio
{
    /// <summary>Which sound a change of hearts makes (F08d). Plain C#.</summary>
    public static class HeartSound
    {
        /// <summary>Hurt for a lost heart, only defeated for the last one, and nothing when hearts are refilled.</summary>
        public static SoundId? For(int before, int after)
        {
            if (after >= before)
            {
                return null;
            }

            return after <= 0 ? SoundId.PlayerDefeated : SoundId.PlayerHurt;
        }
    }
}
