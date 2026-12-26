using System;
using System.Collections.Generic;
using Dashblade.Combat;
using Dashblade.Common;
using Dashblade.Enemies;
using UnityEngine;

namespace Dashblade.Waves
{
    /// <summary>
    /// Thin scene wrapper for one run of the arena (F05), the "Run" object in Arena.unity. The wave rules live in
    /// <see cref="WaveRun"/>, the layout choice in <see cref="LayoutPicker"/>, the group sizes in <see cref="GroupSizes"/>,
    /// the kinds in <see cref="GroupKinds"/> and the spawn positions in <see cref="SpawnPositions"/>; this component
    /// carries them out in the scene: it places the run's pillars, creates each group of each wave's enemies at random
    /// safe positions, fading in (dormant meanwhile),
    /// starts their attack cycles when the fade-in ends, counts their deaths, removes the projectiles when a group or a
    /// wave is cleared, restores the hearts when a wave is cleared, and announces wave changes, victory and defeat.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A fresh run starts whenever the scene loads: the layout is picked, the pillars placed and every group's size
    /// rolled in Awake, and nothing is kept in static state, so reloading the scene is a full restart (with new sizes).
    /// Positions are rolled when each group starts fading in, from the player's position at that moment.
    /// </para>
    /// <para>
    /// Projectiles: every Turret this run creates reports each shot through <see cref="Turret.Fired"/>, and the run
    /// keeps those shots in a list. Clearing a group or a wave removes every shot still in the list, including shots
    /// from Turrets that have died since, without searching the scene.
    /// </para>
    /// <para>
    /// Deaths come from each enemy's <see cref="DashTarget.Killed"/> event and defeat from
    /// <see cref="PlayerHealth.Defeated"/>; both are handled inside the frame they happen. The timers run after the
    /// player, the dash and the damage sources, so a wave spawned or started this frame is first updated next frame,
    /// and the Wave Pause or Group Pause after a clear counts from the frame after the clear.
    /// </para>
    /// <para>
    /// The timers run on game time counted from the first frame the run is shown (<see cref="RunClock"/>), so the
    /// time spent loading the scene never shortens the first Wave Pause. Run Time (<see cref="RunTimer"/>) counts the
    /// same steps, every frame, and stops for good at Victory or Defeat.
    /// </para>
    /// <para>Freezing time (Time.timeScale = 0) freezes the run with everything else.</para>
    /// </remarks>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(PlayerHealth.ExecutionOrder + 2)]
    public sealed class ArenaRun : MonoBehaviour
    {
        [SerializeField] private WaveConfig waveConfig;

        [SerializeField] private ArenaConfig arenaConfig;

        [Tooltip("The player the enemies attack, whose defeat ends the run and whose hearts are restored between waves.")]
        [SerializeField] private PlayerHealth player;

        [SerializeField] private Charger chargerPrefab;

        [SerializeField] private Turret turretPrefab;

        [Tooltip("A 2 × 2 solid square; placed once per pillar of the run's layout.")]
        [SerializeField] private GameObject pillarPrefab;

        [Tooltip("The wave being played or about to appear. Shown for checking; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private int currentWave;

        [Tooltip("The group of the current wave being played or about to appear (1 during the Wave Pause, back to 1 when a wave is cleared). Shown for checking; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private int currentGroup;

        [Tooltip("Enemies of the current group not yet destroyed (0 during a pause). Shown for checking; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private int enemiesLeft;

        [Tooltip("Playing, Victory or Defeat. Shown for checking; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private RunState runState;

        [Tooltip("The pillar layout this run uses. Shown for checking; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private ArenaLayout layout;

        [Tooltip("Seconds of game time since the run was first shown; the Esc pause is not counted, and it stops at Victory or Defeat. Shown for checking and tuning; not editable.")]
        [ReadOnlyInInspector]
        [SerializeField] private float runTime;

        private readonly List<FadingSprite> fadingSprites = new List<FadingSprite>();
        private readonly List<Action> pendingStarts = new List<Action>();
        private readonly List<Projectile> shots = new List<Projectile>();
        private readonly List<SpriteRenderer> spriteBuffer = new List<SpriteRenderer>();
        private readonly RunClock clock = new RunClock();
        private readonly RunTimer timer = new RunTimer();

        // The random source for the layout, the group sizes and the spawn positions.
        private static readonly Func<int, int> RandomIndexBelow = n => UnityEngine.Random.Range(0, n);

        private WaveRun run;
        private WaveDefinition[] waves;
        private SpawnRules spawnRules;
        private ArenaPoint[] pillarPoints;
        private int clearFrame = -1;

        /// <summary>The wave being played or about to appear, 1-based (1 during the first pause).</summary>
        public int CurrentWave => run != null ? run.CurrentWave : 0;

        /// <summary>Enemies of the current group not yet destroyed; 0 during a pause.</summary>
        public int EnemiesLeft => run != null ? run.EnemiesLeft : 0;

        /// <summary>How many waves the run has.</summary>
        public int WaveCount => run != null ? run.WaveCount : 0;

        public RunState RunState => run != null ? run.RunState : RunState.Playing;

        /// <summary>The pillar layout of this run (picked in Awake).</summary>
        public ArenaLayout Layout => layout;

        /// <summary>Seconds of game time since the run was first shown, frozen at Victory or Defeat.</summary>
        public float RunTime => timer.Elapsed;

        /// <summary>
        /// Raised with the new number the moment a wave other than the last is cleared (Current Wave then names the
        /// next wave, which appears after the Wave Pause). Not raised for the first wave: read <see cref="CurrentWave"/>.
        /// </summary>
        public event Action<int> CurrentWaveChanged;

        /// <summary>Raised once, the moment the last enemy of the final wave starts dying. Run State is Victory.</summary>
        public event Action VictoryReached;

        /// <summary>Raised once, the moment the player loses the last heart. Run State is Defeat.</summary>
        public event Action DefeatReached;

        /// <summary>Raised when a group starts to fade in (F08d: the sounds listen to this event and the next four).</summary>
        public event Action GroupArriving;

        /// <summary>Raised when the last enemy of a wave is destroyed, the final wave included.</summary>
        public event Action WaveCleared;

        /// <summary>Raised with each Charger this run creates, before it starts to attack.</summary>
        public event Action<Charger> ChargerCreated;

        /// <summary>Raised with each Turret this run creates, before it starts to attack.</summary>
        public event Action<Turret> TurretCreated;

        /// <summary>Raised with each shot of this run's Turrets, the moment it is fired.</summary>
        public event Action<Projectile> ShotFired;

        private void Awake()
        {
            if (waveConfig == null || arenaConfig == null || player == null
                || chargerPrefab == null || turretPrefab == null || pillarPrefab == null)
            {
                Debug.LogError($"{nameof(ArenaRun)} on '{name}' needs its configs, player, Charger, Turret and pillar prefabs assigned.", this);
                enabled = false;
                return;
            }

            // Once per run, kept for all three waves.
            layout = LayoutPicker.Pick(arenaConfig.ForceLayout, RandomIndexBelow);
            pillarPoints = arenaConfig.PillarPoints(layout);

            try
            {
                waves = waveConfig.BuildWaves();
                run = new WaveRun(waveConfig.WavePause, waveConfig.GroupPause, waveConfig.SpawnFadeTime, RollGroupSizes(waves));
                spawnRules = waveConfig.BuildSpawnRules();

                // No enemies placed: only checks that some grid point is clear of this layout's pillars, so a config
                // that could never place an enemy is reported now rather than when the first group appears.
                SpawnPositions.Pick(0, PlayerPoint(), pillarPoints, spawnRules, RandomIndexBelow);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError($"{nameof(ArenaRun)} on '{name}': invalid {nameof(WaveConfig)} ({exception.Message}).", this);
                run = null;
                enabled = false;
                return;
            }

            run.WaveSpawning += OnWaveSpawning;
            run.FadeInFinished += OnFadeInFinished;
            run.ClearProjectilesRequested += ClearProjectiles;
            run.RestoreHeartsRequested += OnRestoreHeartsRequested;
            run.GroupCleared += OnGroupCleared;
            run.WaveCleared += OnWaveCleared;
            run.CurrentWaveChanged += OnCurrentWaveChanged;
            run.VictoryReached += OnVictoryReached;
            run.DefeatReached += OnDefeatReached;
            player.Defeated += OnPlayerDefeated;

            PlacePillars();
            ShowState();
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                player.Defeated -= OnPlayerDefeated;
            }
        }

        private void Update()
        {
            // Game time counted from the first frame the run is shown: loading the scene is not part of the first
            // Wave Pause (F06). Stepped every frame, so the clock never falls behind.
            float step = clock.Step(Time.timeAsDouble);

            // Run Time counts every frame's step, the frame of a clear included; it stops at Victory or Defeat.
            timer.Step(step);

            // This frame's time passed before the wave was cleared (kills happen in the dash's and the enemies'
            // Updates, which run first), so the Wave Pause starts counting on the next frame.
            if (Time.frameCount != clearFrame)
            {
                run.Tick(step);
            }

            ApplyFade();
            ShowState();
        }

        /// <summary>Every group's size for every wave, rolled once for the whole run (group 1 = the wave's enemy entries).</summary>
        private IReadOnlyList<int>[] RollGroupSizes(WaveDefinition[] definitions)
        {
            var sizes = new IReadOnlyList<int>[definitions.Length];
            for (int i = 0; i < definitions.Length; i++)
            {
                sizes[i] = GroupSizes.Roll(
                    definitions[i].Count,
                    definitions[i].GroupCount,
                    waveConfig.ExtraPerGroupMin,
                    waveConfig.ExtraPerGroupMax,
                    RandomIndexBelow);
            }

            return sizes;
        }

        private ArenaPoint PlayerPoint()
        {
            Vector3 position = player.transform.position;
            return new ArenaPoint(position.x, position.y);
        }

        private void PlacePillars()
        {
            foreach (Vector2 centre in arenaConfig.PillarCentres(layout))
            {
                GameObject pillar = Instantiate(pillarPrefab, new Vector3(centre.x, centre.y, 0f), Quaternion.identity, transform);
                pillar.name = $"{pillarPrefab.name} {layout} ({centre.x:0.##}, {centre.y:0.##})";
            }
        }

        private void OnWaveSpawning(int wave)
        {
            // The group's size was rolled in Awake; its kinds follow the wave's entries and its positions are rolled
            // now, away from where the player stands at this moment.
            int size = run.CurrentGroupSize;
            EnemyKind[] kinds = GroupKinds.For(waves[wave - 1].Enemies, size);
            ArenaPoint[] points = SpawnPositions.Pick(size, PlayerPoint(), pillarPoints, spawnRules, RandomIndexBelow);

            for (int i = 0; i < size; i++)
            {
                var position = new Vector3(points[i].X, points[i].Y, 0f);
                switch (kinds[i])
                {
                    case EnemyKind.Charger:
                        Charger charger = Instantiate(chargerPrefab, position, Quaternion.identity);
                        charger.Initialise(player);
                        Track(charger.gameObject, charger.Target, charger.StartCycle);
                        ChargerCreated?.Invoke(charger);
                        break;

                    case EnemyKind.Turret:
                        Turret turret = Instantiate(turretPrefab, position, Quaternion.identity);
                        turret.Initialise(player);
                        turret.Fired += OnShotFired;
                        Track(turret.gameObject, turret.Target, turret.StartCycle);
                        TurretCreated?.Invoke(turret);
                        break;
                }
            }

            // Fully transparent at once (or further along, if this frame's step went past the end of the pause).
            ApplyFade();
            GroupArriving?.Invoke();
        }

        /// <summary>
        /// Remembers a new, dormant enemy: its death counts for the wave, its visible sprites fade in, and its cycle
        /// starts when the fade-in ends.
        /// </summary>
        private void Track(GameObject enemy, DashTarget target, Action startCycle)
        {
            target.Killed += OnEnemyKilled;
            pendingStarts.Add(startCycle);

            // Only what is drawn now (the body); hidden warning sprites keep their own colours. The colour the death
            // fade uses was read in Awake, before this, so it stays fully opaque.
            enemy.GetComponentsInChildren(spriteBuffer);
            foreach (SpriteRenderer sprite in spriteBuffer)
            {
                if (sprite.enabled)
                {
                    fadingSprites.Add(new FadingSprite(sprite));
                }
            }

            spriteBuffer.Clear();
        }

        private void ApplyFade()
        {
            float progress = run.FadeInProgress;
            foreach (FadingSprite fading in fadingSprites)
            {
                fading.Apply(progress);
            }
        }

        private void OnFadeInFinished(int wave)
        {
            foreach (FadingSprite fading in fadingSprites)
            {
                fading.Apply(1f);
            }

            fadingSprites.Clear();

            // From now solid, destroyable and attacking; the first-attack delay starts here. After a defeat the
            // enemies see the defeated player at once and stay idle (F04).
            foreach (Action startCycle in pendingStarts)
            {
                startCycle();
            }

            pendingStarts.Clear();
        }

        private void OnEnemyKilled(DashTarget target)
        {
            target.Killed -= OnEnemyKilled;
            run.ReportEnemyDestroyed();
            ShowState();
        }

        private void OnShotFired(Projectile shot)
        {
            shots.RemoveAll(s => s == null);
            shots.Add(shot);
            ShotFired?.Invoke(shot);
        }

        /// <summary>Removes every projectile at once, with no fade: hidden now, destroyed at the end of the frame.</summary>
        private void ClearProjectiles()
        {
            foreach (Projectile shot in shots)
            {
                if (shot != null)
                {
                    // Inactive at once, so it cannot hit anything later this frame.
                    shot.gameObject.SetActive(false);
                    Destroy(shot.gameObject);
                }
            }

            shots.Clear();
        }

        private void OnRestoreHeartsRequested()
        {
            player.RestoreHearts();
        }

        private void OnGroupCleared(int wave, int group)
        {
            // Like a wave clear: the Group Pause starts counting on the next frame.
            clearFrame = Time.frameCount;
        }

        private void OnWaveCleared(int wave)
        {
            clearFrame = Time.frameCount;
            WaveCleared?.Invoke();
        }

        private void OnPlayerDefeated()
        {
            run.ReportPlayerDefeated();
            ShowState();
        }

        private void OnCurrentWaveChanged(int wave)
        {
            ShowState();
            CurrentWaveChanged?.Invoke(wave);
        }

        private void OnVictoryReached()
        {
            timer.Stop();
            ShowState();
            VictoryReached?.Invoke();
        }

        private void OnDefeatReached()
        {
            timer.Stop();
            ShowState();
            DefeatReached?.Invoke();
        }

        private void ShowState()
        {
            if (run == null)
            {
                return;
            }

            currentWave = run.CurrentWave;
            currentGroup = run.CurrentGroup;
            enemiesLeft = run.EnemiesLeft;
            runState = run.RunState;
            runTime = timer.Elapsed;
        }

        /// <summary>One sprite fading in: its alpha goes from 0 to its own alpha.</summary>
        private readonly struct FadingSprite
        {
            private readonly SpriteRenderer sprite;
            private readonly float fullAlpha;

            public FadingSprite(SpriteRenderer sprite)
            {
                this.sprite = sprite;
                fullAlpha = sprite.color.a;
            }

            public void Apply(float progress)
            {
                if (sprite == null)
                {
                    return;
                }

                Color color = sprite.color;
                color.a = fullAlpha * Mathf.Clamp01(progress);
                sprite.color = color;
            }
        }
    }
}
