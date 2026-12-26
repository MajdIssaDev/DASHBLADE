namespace Dashblade.Audio
{
    /// <summary>
    /// Every sound of the game (F08d, <c>Docs/Specs/F08d-audio.md</c>). The numbers are saved in SoundConfig.asset, so
    /// they never change; a new sound gets a new number.
    /// </summary>
    public enum SoundId
    {
        Dash = 1,
        EnemyDestroyed = 2,
        ShotDestroyed = 3,
        PlayerHurt = 4,
        PlayerDefeated = 5,
        DashReady = 6,
        ChargerWarning = 7,
        ChargerLaunch = 8,
        ChargerWallStop = 9,
        TurretCharge = 10,
        TurretShot = 11,
        GroupArrives = 12,
        WaveCleared = 13,
        ButtonHover = 14,
        ButtonClick = 15,
        VictoryJingle = 16,
        DefeatJingle = 17,
    }
}
