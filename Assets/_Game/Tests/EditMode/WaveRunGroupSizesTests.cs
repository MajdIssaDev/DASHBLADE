using System;
using System.Collections.Generic;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Groups of different sizes inside a wave (run-length fix amendment, criteria 5, 7, 9 and 12, edge case "Enemies
    /// Left"): <see cref="WaveRun"/> built from each wave's group sizes counts each group's own size.
    /// </summary>
    public sealed class WaveRunGroupSizesTests
    {
        private const float WavePause = 2f;
        private const float GroupPause = 2f;
        private const float SpawnFadeTime = 0.5f;

        /// <summary>Sizes 3/4/6, 3/5/6, 4/5/7: 43 enemies.</summary>
        private static int[][] Sizes() => new[]
        {
            new[] { 3, 4, 6 },
            new[] { 3, 5, 6 },
            new[] { 4, 5, 7 },
        };

        private static WaveRun NewRun() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, Sizes());

        [Test]
        public void EnemiesLeft_IsEachGroupsSize()
        {
            var run = NewRun();
            var spawned = new List<int>();
            run.WaveSpawning += _ => spawned.Add(run.EnemiesLeft);

            PlayToTheEnd(run);

            Assert.That(spawned, Is.EqualTo(new[] { 3, 4, 6, 3, 5, 6, 4, 5, 7 }));
        }

        [Test]
        public void CurrentGroupSize_FollowsTheGroup()
        {
            var run = NewRun();

            // Before the first group appears it already names group 1's size.
            Assert.That(run.CurrentGroupSize, Is.EqualTo(3));

            var seen = new List<string>();
            run.WaveSpawning += w => seen.Add($"{w}:{run.CurrentGroup}:{run.CurrentGroupSize}");
            PlayToTheEnd(run);

            Assert.That(seen, Is.EqualTo(new[]
            {
                "1:1:3", "1:2:4", "1:3:6",
                "2:1:3", "2:2:5", "2:3:6",
                "3:1:4", "3:2:5", "3:3:7",
            }));

            // During a Group Pause it names the next group's size.
            var second = NewRun();
            second.Tick(WavePause + SpawnFadeTime);
            KillAll(second);
            Assert.That(second.Phase, Is.EqualTo(WavePhase.GroupPause));
            Assert.That(second.CurrentGroupSize, Is.EqualTo(4));
        }

        [Test]
        public void FullRun_43Kills_Victory_42Playing()
        {
            var run = NewRun();
            int victories = 0;
            run.VictoryReached += () => victories++;

            int kills = 0;
            for (int guard = 0; guard < 2000 && run.RunState == RunState.Playing; guard++)
            {
                if (run.Phase != WavePhase.Fighting)
                {
                    run.Tick(0.5f);
                    continue;
                }

                Assert.That(run.ReportEnemyDestroyed(), Is.True);
                kills++;
                if (kills == 42)
                {
                    Assert.That(run.RunState, Is.EqualTo(RunState.Playing));
                    Assert.That(run.EnemiesLeft, Is.EqualTo(1));
                }
            }

            Assert.That(kills, Is.EqualTo(43));
            Assert.That(run.RunState, Is.EqualTo(RunState.Victory));
            Assert.That(victories, Is.EqualTo(1));
        }

        [Test]
        public void GroupClear_NeedsTheWholeGroup()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);
            run.Tick(GroupPause + SpawnFadeTime);
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
            Assert.That(run.EnemiesLeft, Is.EqualTo(4));
            int groupClears = 0;
            run.GroupCleared += (_, __) => groupClears++;

            for (int i = 0; i < 3; i++)
            {
                Assert.That(run.ReportEnemyDestroyed(), Is.True);
            }

            Assert.That(groupClears, Is.EqualTo(0));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.Fighting));
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
            Assert.That(run.EnemiesLeft, Is.EqualTo(1));

            Assert.That(run.ReportEnemyDestroyed(), Is.True);
            Assert.That(groupClears, Is.EqualTo(1));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));
            Assert.That(run.CurrentGroup, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_RejectsBadSizes()
        {
            Assert.Throws<ArgumentNullException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, (IReadOnlyList<IReadOnlyList<int>>)null));

            // No waves at all.
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, new int[0][]));

            // A wave with no groups, or a missing wave.
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { new[] { 3 }, new int[0], new[] { 4 } }));
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { new[] { 3 }, null, new[] { 4 } }));

            // A group with fewer than 1 enemy.
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { new[] { 3, 0, 5 } }));
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { new[] { 3, 4 }, new[] { -1 } }));

            // Bad times, as for the other constructors.
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRun(-0.1f, GroupPause, SpawnFadeTime, Sizes()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRun(WavePause, float.NaN, SpawnFadeTime, Sizes()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRun(WavePause, GroupPause, -0.1f, Sizes()));
        }

        [Test]
        public void SameSizeEveryGroup_MatchesTheCountsConstructor()
        {
            var bySizes = new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { new[] { 3, 3, 3 }, new[] { 3, 3 }, new[] { 4 } });
            var byCounts = new WaveRun(WavePause, GroupPause, SpawnFadeTime, new[] { 3, 3, 4 }, new[] { 3, 2, 1 });

            Assert.That(Timeline(bySizes), Is.EqualTo(Timeline(byCounts)));
            Assert.That(bySizes.WaveCount, Is.EqualTo(byCounts.WaveCount));
        }

        // ---------- Helpers ----------

        private static void KillAll(WaveRun run)
        {
            while (run.EnemiesLeft > 0)
            {
                Assert.That(run.ReportEnemyDestroyed(), Is.True);
            }
        }

        private static void PlayToTheEnd(WaveRun run)
        {
            for (int guard = 0; guard < 2000 && run.RunState == RunState.Playing; guard++)
            {
                if (run.Phase == WavePhase.Fighting)
                {
                    KillAll(run);
                }
                else
                {
                    run.Tick(0.5f);
                }
            }

            Assert.That(run.RunState, Is.EqualTo(RunState.Victory));
        }

        /// <summary>Every event and the state after it, for a whole run played in 0.25 s steps.</summary>
        private static List<string> Timeline(WaveRun run)
        {
            var log = new List<string>();
            string State() => $"w{run.CurrentWave} g{run.CurrentGroup}/{run.GroupsInCurrentWave} left{run.EnemiesLeft} {run.Phase} {run.RunState}";
            run.WaveSpawning += w => log.Add($"WaveSpawning {w} {State()}");
            run.FadeInFinished += w => log.Add($"FadeInFinished {w} {State()}");
            run.ClearProjectilesRequested += () => log.Add($"ClearProjectilesRequested {State()}");
            run.RestoreHeartsRequested += () => log.Add($"RestoreHeartsRequested {State()}");
            run.GroupCleared += (w, g) => log.Add($"GroupCleared {w} {g} {State()}");
            run.WaveCleared += w => log.Add($"WaveCleared {w} {State()}");
            run.CurrentWaveChanged += w => log.Add($"CurrentWaveChanged {w} {State()}");
            run.VictoryReached += () => log.Add($"VictoryReached {State()}");

            for (int step = 0; step < 2000 && run.RunState == RunState.Playing; step++)
            {
                if (run.Phase == WavePhase.Fighting)
                {
                    run.ReportEnemyDestroyed();
                    log.Add($"Kill {State()}");
                }
                else
                {
                    run.Tick(0.25f);
                }
            }

            return log;
        }
    }
}
