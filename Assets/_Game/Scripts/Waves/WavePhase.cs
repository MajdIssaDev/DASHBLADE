namespace Dashblade.Waves
{
    /// <summary>Where the current wave is in its cycle.</summary>
    public enum WavePhase
    {
        /// <summary>Wave Pause: empty arena (or only dying enemies) before the current wave's first group appears.</summary>
        Pause,

        /// <summary>
        /// Group Pause: empty arena (or only dying enemies) after a group was cleared, before the current wave's next
        /// group appears. A wave with one group never has one.
        /// </summary>
        GroupPause,

        /// <summary>The current group's enemies are fading in: harmless, not solid, not destroyable.</summary>
        FadingIn,

        /// <summary>The current group's enemies are active; the group ends when Enemies Left reaches 0.</summary>
        Fighting,

        /// <summary>The run has ended (Victory or Defeat). Nothing more ever spawns.</summary>
        Over,
    }
}
