using System;
using System.Collections.Generic;

namespace Dashblade.Waves
{
    /// <summary>
    /// The run's wave rules, advanced by game time. Every wave arrives as one or more groups, each with its own size
    /// (<see cref="CurrentGroupSize"/>); where and what the enemies are is the wrapper's business. Every wave, wave 1 included, goes: Wave Pause (empty arena) → its first group
    /// fades in for Spawn Fade Time → fighting until Enemies Left reaches 0 → group cleared; then, for every later
    /// group, Group Pause → fade-in → fighting → group cleared. Clearing the wave's last group clears the wave.
    /// <para>
    /// A group other than the wave's last is cleared the moment its last enemy starts dying
    /// (<see cref="ReportEnemyDestroyed"/>): leftover projectiles are cleared, hearts are not restored, and the Group
    /// Pause starts. A wave is cleared the moment its last group's last enemy starts dying, and at that moment, in this
    /// order, leftover projectiles are cleared and (except after the final wave) hearts are restored. After the final
    /// wave the run is a Victory; a defeated player makes it a Defeat. Both are final: nothing more ever spawns. A wave
    /// with one group behaves exactly as in F05.
    /// </para>
    /// <para>
    /// Current Wave is the wave being played or about to appear: a pause belongs to the wave that follows it, so
    /// Current Wave reads 1 during the first pause and becomes 2 the moment wave 1's last group is cleared. Current
    /// Group works the same way inside a wave: 1 during the Wave Pause, up by one the moment a group is cleared, back
    /// to 1 when the wave is cleared. At Victory both stay on the last wave and its last group.
    /// </para>
    /// <para>
    /// Time steps of any size are fine: a step that crosses the end of a pause and the end of the fade-in carries its
    /// leftover time on, so nothing drifts.
    /// </para>
    /// <para>
    /// Victory and Defeat on the same frame: whichever is reported first is final and the other
    /// report is ignored. A Victory means the last enemy is gone and the projectiles are cleared,
    /// so nothing can hurt the player any more and a later defeat report is ignored. A Defeat
    /// reported first stands (the player has already reached 0 hearts and faded out, F03), and a
    /// later kill no longer counts.
    /// </para>
    /// </summary>
    public sealed class WaveRun
    {
        // A boundary counts as reached when it is this close (seconds). It absorbs float
        // rounding, so for example 120 steps of 1/60 s reach 2 seconds.
        private const float BoundaryEpsilon = 0.00001f;

        private readonly float wavePause;
        private readonly float groupPause;
        private readonly float spawnFadeTime;

        // groupSizes[wave][group]: how many enemies each group of each wave has (both 0-based here).
        private readonly int[][] groupSizes;

        /// <summary>A run in which every wave arrives as one group (F05).</summary>
        /// <param name="wavePause">Seconds of empty arena before every wave, wave 1 included (spec: 2).</param>
        /// <param name="spawnFadeTime">Seconds a wave's enemies take to fade in (spec: 0.5). 0 means they appear at once.</param>
        /// <param name="enemiesPerWave">How many enemies each wave has, in order (spec: 3, 3, 4). At least one wave; each at least 1.</param>
        public WaveRun(float wavePause, float spawnFadeTime, IReadOnlyList<int> enemiesPerWave)
            : this(wavePause, 0f, spawnFadeTime, enemiesPerWave, OneGroupEach(enemiesPerWave))
        {
        }

        /// <summary>
        /// A run in which every wave arrives as one group (F05), whatever the definitions' Group Count. Use the
        /// constructor with a Group Pause for groups.
        /// </summary>
        /// <param name="wavePause">Seconds of empty arena before every wave, wave 1 included (spec: 2).</param>
        /// <param name="spawnFadeTime">Seconds a wave's enemies take to fade in (spec: 0.5).</param>
        /// <param name="waves">The waves in order; only their enemy counts are used.</param>
        public WaveRun(float wavePause, float spawnFadeTime, IReadOnlyList<WaveDefinition> waves)
            : this(wavePause, spawnFadeTime, CountsOf(waves))
        {
        }

        /// <summary>A run in which every group of a wave has the same size (the wave's enemy count).</summary>
        /// <param name="wavePause">Seconds of empty arena before every wave's first group, wave 1 included (spec: 2).</param>
        /// <param name="groupPause">Seconds of empty arena before every later group of a wave (spec start value: 2).</param>
        /// <param name="spawnFadeTime">Seconds a group's enemies take to fade in (spec: 0.5). 0 means they appear at once.</param>
        /// <param name="enemiesPerWave">How many enemies each group of each wave has, in order (spec: 3, 3, 4). At least one wave; each at least 1.</param>
        /// <param name="groupsPerWave">How many groups each wave arrives in, in order (spec start values: 3, 3, 3). One entry per wave; each at least 1.</param>
        public WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<int> enemiesPerWave, IReadOnlyList<int> groupsPerWave)
            : this(ConstantSizes(wavePause, groupPause, spawnFadeTime, enemiesPerWave, groupsPerWave), wavePause, groupPause, spawnFadeTime)
        {
        }

        /// <summary>A run in which every group of a wave has the wave's enemy count (see the counts constructor).</summary>
        /// <param name="wavePause">Seconds of empty arena before every wave's first group, wave 1 included (spec: 2).</param>
        /// <param name="groupPause">Seconds of empty arena before every later group of a wave (spec start value: 2).</param>
        /// <param name="spawnFadeTime">Seconds a group's enemies take to fade in (spec: 0.5).</param>
        /// <param name="waves">The waves in order; their enemy counts and Group Counts are used.</param>
        public WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<WaveDefinition> waves)
            : this(wavePause, groupPause, spawnFadeTime, CountsOf(waves), GroupCountsOf(waves))
        {
        }

        /// <summary>
        /// A run in which each group has its own size (run-length fix amendment: sizes rolled once per run by
        /// <see cref="GroupSizes"/>). Each wave arrives in as many groups as its list has entries.
        /// </summary>
        /// <param name="wavePause">Seconds of empty arena before every wave's first group, wave 1 included (spec: 2).</param>
        /// <param name="groupPause">Seconds of empty arena before every later group of a wave (spec start value: 2).</param>
        /// <param name="spawnFadeTime">Seconds a group's enemies take to fade in (spec: 0.5). 0 means they appear at once.</param>
        /// <param name="groupSizesPerWave">
        /// For each wave in order, the size of each of its groups in order (for example 3/4/6, 3/5/6, 4/5/7). At least one
        /// wave; every wave at least one group; every group at least 1 enemy. Copied, so later changes to the lists do
        /// not change the run.
        /// </param>
        public WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<IReadOnlyList<int>> groupSizesPerWave)
            : this(CopySizes(wavePause, groupPause, spawnFadeTime, groupSizesPerWave), wavePause, groupPause, spawnFadeTime)
        {
        }

        // Every public constructor ends here, with the times and sizes already checked.
        private WaveRun(int[][] groupSizes, float wavePause, float groupPause, float spawnFadeTime)
        {
            this.groupSizes = groupSizes;
            this.wavePause = wavePause;
            this.groupPause = groupPause;
            this.spawnFadeTime = spawnFadeTime;
        }

        /// <summary>
        /// A pause has ended: create the current wave's enemies now (1-based wave number), in their fading-in state:
        /// harmless, not solid, not destroyable, no warning. Raised once for every group of the wave, each time with the
        /// same wave number; read <see cref="CurrentGroup"/> for which group it is and <see cref="CurrentGroupSize"/>
        /// (equal to <see cref="EnemiesLeft"/> at that moment) for how many enemies to create.
        /// </summary>
        public event Action<int> WaveSpawning;

        /// <summary>
        /// The current group's fade-in has ended: make its enemies solid and destroyable and start their attack cycles
        /// (their first-attack delay starts now). Raised once per group, with the wave number. Also raised when the
        /// fade-in finishes after a defeat, so fading enemies do not stay half-visible.
        /// </summary>
        public event Action<int> FadeInFinished;

        /// <summary>A group or a wave was cleared: remove every projectile at once, no fade. Raised first, for every group and every wave.</summary>
        public event Action ClearProjectilesRequested;

        /// <summary>A wave other than the final one was cleared: restore hearts (F03). Raised after <see cref="ClearProjectilesRequested"/>. Never raised for a group clear.</summary>
        public event Action RestoreHeartsRequested;

        /// <summary>
        /// A group other than its wave's last was cleared, with the wave and the cleared group (both 1-based). Raised
        /// after <see cref="ClearProjectilesRequested"/>; by then <see cref="CurrentGroup"/> already names the next group
        /// and the Group Pause has started. Not raised for a wave's last group: that clear is a wave clear, announced by
        /// <see cref="WaveCleared"/> exactly as in F05.
        /// </summary>
        public event Action<int, int> GroupCleared;

        /// <summary>
        /// The given wave (1-based) was cleared (its last group). Announcement for later features (feedback,
        /// HUD); raised after the clear and restore requests, for every wave including the final one.
        /// </summary>
        public event Action<int> WaveCleared;

        /// <summary>Current Wave changed (F07 HUD), with the new number. Not raised for the initial 1, nor for a group clear.</summary>
        public event Action<int> CurrentWaveChanged;

        /// <summary>The final wave was cleared: Run State is now Victory (F06).</summary>
        public event Action VictoryReached;

        /// <summary>The player was defeated: Run State is now Defeat (F06).</summary>
        public event Action DefeatReached;

        /// <summary>How many waves the run has.</summary>
        public int WaveCount => groupSizes.Length;

        /// <summary>The wave being played or about to appear, 1-based. 1 during the first pause.</summary>
        public int CurrentWave { get; private set; } = 1;

        /// <summary>
        /// The group of the current wave being played or about to appear, 1-based: 1 during the Wave Pause, up by one
        /// the moment a group is cleared, back to 1 when the wave is cleared.
        /// </summary>
        public int CurrentGroup { get; private set; } = 1;

        /// <summary>How many groups the current wave arrives in.</summary>
        public int GroupsInCurrentWave => groupSizes[CurrentWave - 1].Length;

        /// <summary>
        /// How many enemies the current group has (or will have, during the pause before it): the size Enemies Left
        /// starts from when the group starts fading in. At Victory it stays on the last group's size.
        /// </summary>
        public int CurrentGroupSize => groupSizes[CurrentWave - 1][CurrentGroup - 1];

        /// <summary>Enemies of the current group not yet destroyed. 0 during either pause; the group's size from the moment the group starts fading in.</summary>
        public int EnemiesLeft { get; private set; }

        public RunState RunState { get; private set; } = RunState.Playing;

        public WavePhase Phase { get; private set; } = WavePhase.Pause;

        /// <summary>Seconds spent in the current phase, including leftover carried over from the step that entered it.</summary>
        public float TimeInPhase { get; private set; }

        /// <summary>True while the current group's enemies are fading in.</summary>
        public bool IsFadingIn => Phase == WavePhase.FadingIn;

        /// <summary>
        /// How far the current group's fade-in has got: 0 during either pause, rising linearly from 0 to 1 while fading
        /// in, 1 once the enemies have fully appeared and after the run has ended.
        /// </summary>
        public float FadeInProgress
        {
            get
            {
                switch (Phase)
                {
                    case WavePhase.Pause:
                    case WavePhase.GroupPause:
                        return 0f;
                    case WavePhase.FadingIn:
                        if (!(spawnFadeTime > 0f))
                        {
                            return 1f;
                        }

                        float t = TimeInPhase / spawnFadeTime;
                        return t < 0f ? 0f : (t > 1f ? 1f : t);
                    default:
                        return 1f;
                }
            }
        }

        /// <summary>
        /// Advances the pause and fade-in timers by game time. Call once per frame. Steps of 0
        /// or less are ignored. One step may end a pause and the fade-in together; the events
        /// are raised in order inside this call.
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (!(deltaTime > 0f) || Phase == WavePhase.Over)
            {
                return;
            }

            TimeInPhase += deltaTime;

            while (true)
            {
                switch (Phase)
                {
                    case WavePhase.Pause:
                        if (!Reached(wavePause))
                        {
                            return;
                        }

                        SpawnGroup(Leftover(wavePause));
                        break;

                    case WavePhase.GroupPause:
                        if (!Reached(groupPause))
                        {
                            return;
                        }

                        SpawnGroup(Leftover(groupPause));
                        break;

                    case WavePhase.FadingIn:
                        if (!Reached(spawnFadeTime))
                        {
                            return;
                        }

                        Enter(RunState == RunState.Playing ? WavePhase.Fighting : WavePhase.Over, Leftover(spawnFadeTime));
                        FadeInFinished?.Invoke(CurrentWave);
                        break;

                    default:
                        // Fighting ends only through kills; Over never changes.
                        return;
                }
            }
        }

        /// <summary>
        /// An enemy of the current group has started its death fade. Call once per enemy, at the
        /// moment it is destroyed. Ignored (returns false) unless the group is being fought: fading
        /// enemies cannot be destroyed, and after Victory or Defeat nothing counts. When this was
        /// the last enemy the group (and, for the wave's last group, the wave) is cleared inside
        /// this call, exactly once.
        /// </summary>
        /// <returns>True if the kill was counted.</returns>
        public bool ReportEnemyDestroyed()
        {
            if (RunState != RunState.Playing || Phase != WavePhase.Fighting || EnemiesLeft <= 0)
            {
                return false;
            }

            EnemiesLeft--;
            if (EnemiesLeft == 0)
            {
                if (CurrentGroup < GroupsInCurrentWave)
                {
                    ClearGroup();
                }
                else
                {
                    ClearWave();
                }
            }

            return true;
        }

        /// <summary>
        /// The player reached 0 hearts. Run State becomes Defeat and no further group or wave appears. A
        /// fade-in already running finishes (raising <see cref="FadeInFinished"/>) so those enemies
        /// are fully visible; everything else stops at once. Ignored (returns false) after Victory
        /// or a previous Defeat.
        /// </summary>
        /// <returns>True if this report ended the run.</returns>
        public bool ReportPlayerDefeated()
        {
            if (RunState != RunState.Playing)
            {
                return false;
            }

            RunState = RunState.Defeat;
            if (Phase != WavePhase.FadingIn)
            {
                Enter(WavePhase.Over, 0f);
            }

            DefeatReached?.Invoke();
            return true;
        }

        private void SpawnGroup(float leftover)
        {
            Enter(WavePhase.FadingIn, leftover);
            EnemiesLeft = CurrentGroupSize;
            WaveSpawning?.Invoke(CurrentWave);
        }

        private void ClearGroup()
        {
            int clearedGroup = CurrentGroup;

            // State first, so every subscriber below sees the run as it now is.
            CurrentGroup = clearedGroup + 1;
            Enter(WavePhase.GroupPause, 0f);

            ClearProjectilesRequested?.Invoke();
            GroupCleared?.Invoke(CurrentWave, clearedGroup);
        }

        private void ClearWave()
        {
            int clearedWave = CurrentWave;
            bool isFinalWave = clearedWave == groupSizes.Length;

            // State first, so every subscriber below sees the run as it now is.
            if (isFinalWave)
            {
                RunState = RunState.Victory;
                Enter(WavePhase.Over, 0f);
            }
            else
            {
                CurrentWave = clearedWave + 1;
                CurrentGroup = 1;
                Enter(WavePhase.Pause, 0f);
            }

            ClearProjectilesRequested?.Invoke();
            if (!isFinalWave)
            {
                RestoreHeartsRequested?.Invoke();
            }

            WaveCleared?.Invoke(clearedWave);

            if (isFinalWave)
            {
                VictoryReached?.Invoke();
            }
            else
            {
                CurrentWaveChanged?.Invoke(CurrentWave);
            }
        }

        private void Enter(WavePhase phase, float timeAlreadySpent)
        {
            Phase = phase;
            TimeInPhase = timeAlreadySpent;
        }

        private bool Reached(float duration) => TimeInPhase >= duration - BoundaryEpsilon;

        private float Leftover(float duration) => Math.Max(0f, TimeInPhase - duration);

        private static void CheckTimes(float wavePause, float groupPause, float spawnFadeTime)
        {
            if (!(wavePause >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(wavePause), wavePause, "Must be 0 or more.");
            }

            if (!(groupPause >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(groupPause), groupPause, "Must be 0 or more.");
            }

            if (!(spawnFadeTime >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(spawnFadeTime), spawnFadeTime, "Must be 0 or more.");
            }
        }

        /// <summary>Checks the times and the counts, then gives every group of each wave the wave's enemy count.</summary>
        private static int[][] ConstantSizes(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<int> enemiesPerWave, IReadOnlyList<int> groupsPerWave)
        {
            CheckTimes(wavePause, groupPause, spawnFadeTime);

            if (enemiesPerWave == null)
            {
                throw new ArgumentNullException(nameof(enemiesPerWave));
            }

            if (enemiesPerWave.Count == 0)
            {
                throw new ArgumentException("A run needs at least one wave.", nameof(enemiesPerWave));
            }

            if (groupsPerWave == null)
            {
                throw new ArgumentNullException(nameof(groupsPerWave));
            }

            if (groupsPerWave.Count != enemiesPerWave.Count)
            {
                throw new ArgumentException($"{groupsPerWave.Count} group counts for {enemiesPerWave.Count} waves; give one per wave.", nameof(groupsPerWave));
            }

            var sizes = new int[enemiesPerWave.Count][];
            for (int i = 0; i < enemiesPerWave.Count; i++)
            {
                if (enemiesPerWave[i] < 1)
                {
                    throw new ArgumentException($"Wave {i + 1} has {enemiesPerWave[i]} enemies; every wave needs at least 1.", nameof(enemiesPerWave));
                }

                if (groupsPerWave[i] < 1)
                {
                    throw new ArgumentException($"Wave {i + 1} has {groupsPerWave[i]} groups; every wave needs at least 1.", nameof(groupsPerWave));
                }

                sizes[i] = new int[groupsPerWave[i]];
                for (int g = 0; g < sizes[i].Length; g++)
                {
                    sizes[i][g] = enemiesPerWave[i];
                }
            }

            return sizes;
        }

        /// <summary>Checks the times and the sizes, then copies the sizes.</summary>
        private static int[][] CopySizes(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<IReadOnlyList<int>> groupSizesPerWave)
        {
            CheckTimes(wavePause, groupPause, spawnFadeTime);

            if (groupSizesPerWave == null)
            {
                throw new ArgumentNullException(nameof(groupSizesPerWave));
            }

            if (groupSizesPerWave.Count == 0)
            {
                throw new ArgumentException("A run needs at least one wave.", nameof(groupSizesPerWave));
            }

            var sizes = new int[groupSizesPerWave.Count][];
            for (int i = 0; i < sizes.Length; i++)
            {
                IReadOnlyList<int> wave = groupSizesPerWave[i];
                if (wave == null || wave.Count == 0)
                {
                    throw new ArgumentException($"Wave {i + 1} has no groups; every wave needs at least one.", nameof(groupSizesPerWave));
                }

                sizes[i] = new int[wave.Count];
                for (int g = 0; g < wave.Count; g++)
                {
                    if (wave[g] < 1)
                    {
                        throw new ArgumentException($"Wave {i + 1}, group {g + 1} has {wave[g]} enemies; every group needs at least 1.", nameof(groupSizesPerWave));
                    }

                    sizes[i][g] = wave[g];
                }
            }

            return sizes;
        }

        private static int[] OneGroupEach(IReadOnlyList<int> enemiesPerWave)
        {
            // A missing list is reported by the main constructor, with the right parameter name.
            if (enemiesPerWave == null)
            {
                return null;
            }

            var groups = new int[enemiesPerWave.Count];
            for (int i = 0; i < groups.Length; i++)
            {
                groups[i] = 1;
            }

            return groups;
        }

        private static int[] CountsOf(IReadOnlyList<WaveDefinition> waves)
        {
            CheckWaves(waves);
            var counts = new int[waves.Count];
            for (int i = 0; i < waves.Count; i++)
            {
                counts[i] = waves[i].Count;
            }

            return counts;
        }

        private static int[] GroupCountsOf(IReadOnlyList<WaveDefinition> waves)
        {
            CheckWaves(waves);
            var groups = new int[waves.Count];
            for (int i = 0; i < waves.Count; i++)
            {
                groups[i] = waves[i].GroupCount;
            }

            return groups;
        }

        private static void CheckWaves(IReadOnlyList<WaveDefinition> waves)
        {
            if (waves == null)
            {
                throw new ArgumentNullException(nameof(waves));
            }

            for (int i = 0; i < waves.Count; i++)
            {
                if (waves[i] == null)
                {
                    throw new ArgumentException($"Wave {i + 1} is missing.", nameof(waves));
                }
            }
        }
    }
}
