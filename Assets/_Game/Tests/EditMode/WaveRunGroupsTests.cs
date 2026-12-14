using System;
using System.Collections.Generic;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Groups within each wave (run-length fix, criteria 4–9 and edge cases): every wave arrives as Group Count groups
    /// of its own enemies; a Wave Pause comes before its first group and a Group Pause before every later group.
    /// </summary>
    public sealed class WaveRunGroupsTests
    {
        private const float WavePause = 2f;
        private const float GroupPause = 2f;
        private const float SpawnFadeTime = 0.5f;
        private const float Tolerance = 0.0001f;

        /// <summary>The F05 waves (enemies 3, 3, 4), each with the given Group Count.</summary>
        private static WaveDefinition[] Waves(int groupCount) =>
            SpecArena.Waves().Select(w => new WaveDefinition(w.Enemies, groupCount)).ToArray();

        /// <summary>Run 2 s / 2 s / 0.5 s, enemies 3, 3, 4, groups 3, 3, 3.</summary>
        private static WaveRun NewRun(float groupPause = GroupPause) =>
            new WaveRun(WavePause, groupPause, SpawnFadeTime, Waves(3));

        [Test]
        public void FirstGroup_StartsAfterWavePause()
        {
            var run = NewRun();
            var log = new Recorder(run);
            Assert.That(run.CurrentGroup, Is.EqualTo(1));

            run.Tick(1.99f);
            Assert.That(log.Count("WaveSpawning"), Is.EqualTo(0));

            run.Tick(0.01f);
            Assert.That(log.Names, Is.EqualTo(new[] { "WaveSpawning 1" }));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.FadingIn));
            Assert.That(run.CurrentWave, Is.EqualTo(1));
            Assert.That(run.CurrentGroup, Is.EqualTo(1));
            Assert.That(run.GroupsInCurrentWave, Is.EqualTo(3));
            Assert.That(run.EnemiesLeft, Is.EqualTo(3));
        }

        [Test]
        public void ClearingAGroup_StartsGroupPause_SameWave()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);

            KillAll(run);

            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));
            Assert.That(run.CurrentWave, Is.EqualTo(1));
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
            Assert.That(run.EnemiesLeft, Is.EqualTo(0));
            Assert.That(run.RunState, Is.EqualTo(RunState.Playing));
        }

        [Test]
        public void GroupClear_ClearsShots_NotHearts()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            var log = new Recorder(run);

            KillAll(run);

            Assert.That(log.Count("ClearProjectilesRequested"), Is.EqualTo(1));
            Assert.That(log.Count("RestoreHeartsRequested"), Is.EqualTo(0));
            Assert.That(log.Names, Is.EqualTo(new[] { "ClearProjectilesRequested", "GroupCleared 1 1" }));
        }

        [Test]
        public void GroupClear_IsNotAWaveClear()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            var log = new Recorder(run);

            // State first: subscribers already see the next group's pause.
            int groupSeen = 0;
            WavePhase phaseSeen = WavePhase.Fighting;
            run.ClearProjectilesRequested += () =>
            {
                groupSeen = run.CurrentGroup;
                phaseSeen = run.Phase;
            };

            KillAll(run);

            Assert.That(log.Count("WaveCleared"), Is.EqualTo(0));
            Assert.That(log.Count("CurrentWaveChanged"), Is.EqualTo(0));
            Assert.That(log.Count("GroupCleared"), Is.EqualTo(1));
            Assert.That(log.Count("GroupCleared 1 1"), Is.EqualTo(1));
            Assert.That(groupSeen, Is.EqualTo(2));
            Assert.That(phaseSeen, Is.EqualTo(WavePhase.GroupPause));
        }

        [Test]
        public void GroupPause_ThenSameWaveSpawnsAgain()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);
            var log = new Recorder(run);

            run.Tick(1.99f);
            Assert.That(log.Count("WaveSpawning"), Is.EqualTo(0));

            run.Tick(0.01f);
            Assert.That(log.Names, Is.EqualTo(new[] { "WaveSpawning 1" }));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.FadingIn));
            Assert.That(run.CurrentWave, Is.EqualTo(1));
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
            Assert.That(run.EnemiesLeft, Is.EqualTo(3));

            run.Tick(SpawnFadeTime);
            Assert.That(log.Names, Is.EqualTo(new[] { "WaveSpawning 1", "FadeInFinished 1" }));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.Fighting));
        }

        [Test]
        public void GroupPause_UsesItsOwnLength()
        {
            var run = NewRun(groupPause: 5f);
            var log = new Recorder(run);

            // The first group still waits for the Wave Pause (2 s).
            run.Tick(WavePause);
            Assert.That(log.Count("WaveSpawning"), Is.EqualTo(1));
            run.Tick(SpawnFadeTime);
            KillAll(run);

            run.Tick(4.9f);
            Assert.That(log.Count("WaveSpawning"), Is.EqualTo(1));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));

            run.Tick(0.1f);
            Assert.That(log.Count("WaveSpawning"), Is.EqualTo(2));
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
        }

        [Test]
        public void LastGroup_ClearsTheWave_AsBefore()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);
            run.Tick(GroupPause + SpawnFadeTime);
            KillAll(run);
            run.Tick(GroupPause + SpawnFadeTime);
            Assert.That(run.CurrentGroup, Is.EqualTo(3));
            var log = new Recorder(run);

            KillAll(run);

            // Exactly F05's wave clear; the last group's clear is announced by WaveCleared only.
            Assert.That(log.Names, Is.EqualTo(new[] { "ClearProjectilesRequested", "RestoreHeartsRequested", "WaveCleared 1", "CurrentWaveChanged 2" }));
            Assert.That(log.Count("RestoreHeartsRequested"), Is.EqualTo(1));
            Assert.That(run.CurrentWave, Is.EqualTo(2));
            Assert.That(run.CurrentGroup, Is.EqualTo(1));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.Pause));
            Assert.That(run.EnemiesLeft, Is.EqualTo(0));
        }

        [Test]
        public void FullRun_ThirtyKills_Victory()
        {
            var run = NewRun();
            var log = new Recorder(run);
            var spawns = new List<string>();
            run.WaveSpawning += w => spawns.Add($"{w}:{run.CurrentGroup}:{run.EnemiesLeft}");

            int kills = 0;
            for (int guard = 0; guard < 1000 && run.RunState == RunState.Playing; guard++)
            {
                if (run.Phase != WavePhase.Fighting)
                {
                    run.Tick(0.5f);
                    continue;
                }

                Assert.That(run.ReportEnemyDestroyed(), Is.True);
                kills++;
                if (kills == 29)
                {
                    Assert.That(run.RunState, Is.EqualTo(RunState.Playing));
                    Assert.That(run.EnemiesLeft, Is.EqualTo(1));
                }
            }

            Assert.That(kills, Is.EqualTo(30));
            Assert.That(run.RunState, Is.EqualTo(RunState.Victory));
            Assert.That(log.Count("VictoryReached"), Is.EqualTo(1));
            Assert.That(spawns, Is.EqualTo(new[]
            {
                "1:1:3", "1:2:3", "1:3:3",
                "2:1:3", "2:2:3", "2:3:3",
                "3:1:4", "3:2:4", "3:3:4",
            }));
            Assert.That(log.Count("RestoreHeartsRequested"), Is.EqualTo(2));
            Assert.That(log.Count("ClearProjectilesRequested"), Is.EqualTo(9));

            run.Tick(100f);
            Assert.That(spawns.Count, Is.EqualTo(9));
        }

        [Test]
        public void KillDuringGroupPause_IsIgnored()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);
            run.Tick(1f);
            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));

            Assert.That(run.ReportEnemyDestroyed(), Is.False);
            Assert.That(run.EnemiesLeft, Is.EqualTo(0));
            Assert.That(run.CurrentGroup, Is.EqualTo(2));
        }

        [Test]
        public void DefeatDuringGroupPause_NothingMoreSpawns()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);
            run.Tick(1f);
            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));
            var log = new Recorder(run);

            Assert.That(run.ReportPlayerDefeated(), Is.True);
            run.Tick(10f);

            Assert.That(log.Names, Is.EqualTo(new[] { "DefeatReached" }));
            Assert.That(run.RunState, Is.EqualTo(RunState.Defeat));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.Over));
        }

        [Test]
        public void FadeInProgress_IsZeroDuringGroupPause()
        {
            var run = NewRun();
            run.Tick(WavePause + SpawnFadeTime);
            KillAll(run);

            Assert.That(run.Phase, Is.EqualTo(WavePhase.GroupPause));
            Assert.That(run.FadeInProgress, Is.EqualTo(0f));
            run.Tick(1f);
            Assert.That(run.FadeInProgress, Is.EqualTo(0f));

            run.Tick(1f);
            Assert.That(run.Phase, Is.EqualTo(WavePhase.FadingIn));
            Assert.That(run.FadeInProgress, Is.EqualTo(0f).Within(Tolerance));
            run.Tick(0.25f);
            Assert.That(run.FadeInProgress, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void OneGroupPerWave_BehavesAsF05()
        {
            // Group Pause 5 differs from the Wave Pause, so a Group Pause after the clear would show.
            var run = new WaveRun(WavePause, 5f, SpawnFadeTime, new[] { 3, 3, 4 }, new[] { 1, 1, 1 });
            run.Tick(WavePause + SpawnFadeTime);
            Assert.That(run.GroupsInCurrentWave, Is.EqualTo(1));
            var log = new Recorder(run);

            KillAll(run);

            Assert.That(log.Names, Is.EqualTo(new[] { "ClearProjectilesRequested", "RestoreHeartsRequested", "WaveCleared 1", "CurrentWaveChanged 2" }));
            Assert.That(run.CurrentWave, Is.EqualTo(2));
            Assert.That(run.CurrentGroup, Is.EqualTo(1));
            Assert.That(run.Phase, Is.EqualTo(WavePhase.Pause));

            run.Tick(WavePause);
            Assert.That(log.Names.Last(), Is.EqualTo("WaveSpawning 2"));
        }

        [Test]
        public void Constructor_RejectsBadGroups()
        {
            int[] enemies = { 3, 3, 4 };
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, enemies, new[] { 3, 0, 3 }));
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, enemies, new[] { 3, -1, 3 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRun(WavePause, -0.1f, SpawnFadeTime, enemies, new[] { 3, 3, 3 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRun(WavePause, float.NaN, SpawnFadeTime, enemies, new[] { 3, 3, 3 }));
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, enemies, new[] { 3, 3 }));
            Assert.Throws<ArgumentException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, enemies, new[] { 3, 3, 3, 3 }));
            Assert.Throws<ArgumentNullException>(() => new WaveRun(WavePause, GroupPause, SpawnFadeTime, enemies, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveDefinition(SpecArena.Waves()[0].Enemies, 0));
        }

        // ---------- Helpers ----------

        private static void KillAll(WaveRun run)
        {
            while (run.EnemiesLeft > 0)
            {
                Assert.That(run.ReportEnemyDestroyed(), Is.True);
            }
        }

        /// <summary>Records every event as "Name wave" ("GroupCleared wave group" for a group clear).</summary>
        private sealed class Recorder
        {
            public Recorder(WaveRun run)
            {
                run.WaveSpawning += w => Names.Add($"WaveSpawning {w}");
                run.FadeInFinished += w => Names.Add($"FadeInFinished {w}");
                run.ClearProjectilesRequested += () => Names.Add("ClearProjectilesRequested");
                run.RestoreHeartsRequested += () => Names.Add("RestoreHeartsRequested");
                run.GroupCleared += (w, g) => Names.Add($"GroupCleared {w} {g}");
                run.WaveCleared += w => Names.Add($"WaveCleared {w}");
                run.CurrentWaveChanged += w => Names.Add($"CurrentWaveChanged {w}");
                run.VictoryReached += () => Names.Add("VictoryReached");
                run.DefeatReached += () => Names.Add("DefeatReached");
            }

            public List<string> Names { get; } = new List<string>();

            public int Count(string prefix) => Names.Count(n => n.StartsWith(prefix, StringComparison.Ordinal));
        }
    }
}
