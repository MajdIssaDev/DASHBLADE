using System;
using UnityEngine;

namespace Dashblade.Waves
{
    /// <summary>
    /// Tuning numbers and contents of the run's waves (F05). The asset lives at Assets/_Game/Config/WaveConfig.asset.
    /// The wave rules themselves live in <see cref="WaveRun"/>; this asset only feeds them.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "Dashblade/Wave Config")]
    public sealed class WaveConfig : ScriptableObject
    {
        [Tooltip("Seconds of empty arena before every wave, wave 1 included.")]
        [Min(0f)]
        [SerializeField] private float wavePause = 2f;

        [Tooltip("Seconds of empty arena before every later group of a wave, after the previous group was cleared.")]
        [Min(0f)]
        [SerializeField] private float groupPause = 2f;

        [Tooltip("Seconds a wave's enemies take to fade in. Meanwhile they are harmless, not solid and cannot be destroyed.")]
        [Min(0f)]
        [SerializeField] private float spawnFadeTime = 0.5f;

        [Tooltip("Fewest extra enemies each later group of a wave has over the group before it (group 1 has the wave's own enemy entries). Rolled at random once per run.")]
        [Min(0)]
        [SerializeField] private int extraPerGroupMin = 1;

        [Tooltip("Most extra enemies each later group of a wave has over the group before it; inclusive, and not below Extra Per Group Min. 0 and 0 give every group group 1's size.")]
        [Min(0)]
        [SerializeField] private int extraPerGroupMax = 2;

        [Tooltip("Lowest x an enemy's centre may appear at (2 units of floor from the left wall).")]
        [SerializeField] private float spawnMinX = -14f;

        [Tooltip("Highest x an enemy's centre may appear at (2 units of floor from the right wall).")]
        [SerializeField] private float spawnMaxX = 14f;

        [Tooltip("Lowest y an enemy's centre may appear at (2 units of floor from the bottom wall).")]
        [SerializeField] private float spawnMinY = -7f;

        [Tooltip("Highest y an enemy's centre may appear at (2 units of floor from the top wall).")]
        [SerializeField] private float spawnMaxY = 7f;

        [Tooltip("Straight-line distance an enemy's centre keeps from the player's centre when its group starts fading in, at least.")]
        [Min(0f)]
        [SerializeField] private float spawnMinDistanceFromPlayer = 6f;

        [Tooltip("An enemy's centre differs from every pillar centre by at least this in x or in y (3 leaves 2 units of floor beyond a 2 × 2 pillar's edge).")]
        [Min(0f)]
        [SerializeField] private float spawnMinOffsetFromPillars = 3f;

        [Tooltip("Straight-line distance between the centres of any two enemies of a group, at least (may be broken only in the fallback when no point fits).")]
        [Min(0f)]
        [SerializeField] private float spawnMinGapBetweenEnemies = 3f;

        [Tooltip("Spacing of the grid of points enemies are picked from, starting at (Spawn Min X, Spawn Min Y). At least 0.1.")]
        [Min(SpawnRules.MinGridStep)]
        [SerializeField] private float spawnGridStep = 0.5f;

        [Tooltip("The waves in order. Each wave's enemy entries set group 1's size and kinds (one kind, or Charger and Turret alternating when mixed). Their positions are no longer used for spawning: every group appears at random safe positions.")]
        [SerializeField] private Wave[] waves =
        {
            new Wave(
                new WaveEnemyEntry(EnemyKind.Charger, 10f, 6f),
                new WaveEnemyEntry(EnemyKind.Charger, 10f, -6f),
                new WaveEnemyEntry(EnemyKind.Charger, 13f, 0f)),
            new Wave(
                new WaveEnemyEntry(EnemyKind.Turret, 12f, 5f),
                new WaveEnemyEntry(EnemyKind.Turret, 12f, -5f),
                new WaveEnemyEntry(EnemyKind.Turret, 0f, -7f)),
            new Wave(
                new WaveEnemyEntry(EnemyKind.Charger, 8f, 6f),
                new WaveEnemyEntry(EnemyKind.Charger, 8f, -6f),
                new WaveEnemyEntry(EnemyKind.Turret, 13f, 3f),
                new WaveEnemyEntry(EnemyKind.Turret, 13f, -3f)),
        };

        public float WavePause => wavePause;

        public float SpawnFadeTime => spawnFadeTime;

        public float GroupPause => groupPause;

        /// <summary>Fewest extra enemies a later group has over the one before (spec: 1).</summary>
        public int ExtraPerGroupMin => extraPerGroupMin;

        /// <summary>Most extra enemies a later group has over the one before, inclusive (spec: 2).</summary>
        public int ExtraPerGroupMax => extraPerGroupMax;

        /// <summary>The spawn rules as plain data for <see cref="SpawnPositions"/>, a fresh copy on every call.</summary>
        /// <exception cref="ArgumentException">A value the rules reject (only possible by editing the asset by hand, e.g. Spawn Min X above Spawn Max X).</exception>
        public SpawnRules BuildSpawnRules() => new SpawnRules(
            spawnMinX,
            spawnMaxX,
            spawnMinY,
            spawnMaxY,
            spawnMinDistanceFromPlayer,
            spawnMinOffsetFromPillars,
            spawnMinGapBetweenEnemies,
            spawnGridStep);

        /// <summary>The waves as plain data for <see cref="WaveRun"/>, a fresh copy on every call.</summary>
        public WaveDefinition[] BuildWaves()
        {
            Wave[] source = waves ?? Array.Empty<Wave>();
            var result = new WaveDefinition[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                WaveEnemyEntry[] entries = source[i]?.Enemies ?? Array.Empty<WaveEnemyEntry>();
                var enemies = new WaveEnemy[entries.Length];
                for (int e = 0; e < entries.Length; e++)
                {
                    enemies[e] = new WaveEnemy(entries[e].Kind, entries[e].Position.x, entries[e].Position.y);
                }

                // A Group Count below 1 (only possible by editing the asset by hand) is rejected by WaveDefinition.
                result[i] = new WaveDefinition(enemies, source[i]?.GroupCount ?? 1);
            }

            return result;
        }

        /// <summary>One wave in the Inspector: its enemy entries (group 1's size and kinds), and how many groups it arrives in.</summary>
        [Serializable]
        public sealed class Wave
        {
            [Tooltip("Group 1 of this wave: how many enemies and which kinds. The positions are kept but no longer used for spawning (every group appears at random safe positions).")]
            [SerializeField] private WaveEnemyEntry[] enemies = Array.Empty<WaveEnemyEntry>();

            [Tooltip("How many groups this wave arrives in, one after another; each later group has Extra Per Group Min to Max more enemies than the one before. Hearts are restored only after the last group. 1 is a single appearance (F05).")]
            [Min(1)]
            [SerializeField] private int groupCount = 3;

            public Wave()
            {
            }

            public Wave(params WaveEnemyEntry[] enemies)
            {
                this.enemies = enemies;
            }

            public WaveEnemyEntry[] Enemies => enemies;

            public int GroupCount => groupCount;
        }

        /// <summary>One enemy of a wave in the Inspector: what it is and where its centre appears.</summary>
        [Serializable]
        public struct WaveEnemyEntry
        {
            [SerializeField] private EnemyKind kind;
            [SerializeField] private Vector2 position;

            public WaveEnemyEntry(EnemyKind kind, float x, float y)
            {
                this.kind = kind;
                position = new Vector2(x, y);
            }

            public EnemyKind Kind => kind;

            public Vector2 Position => position;
        }
    }
}
