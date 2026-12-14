using System;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// The kinds of each group (run-length fix amendment, criteria 9 and 12, edge case "Wave 3's kinds"): a wave whose
    /// first group is one kind gives only that kind; a mixed wave alternates Charger, Turret, Charger…
    /// </summary>
    public sealed class GroupKindsTests
    {
        private const EnemyKind C = EnemyKind.Charger;
        private const EnemyKind T = EnemyKind.Turret;

        [Test]
        public void AllChargerWave_GivesAllChargers()
        {
            WaveEnemy[] wave1 = SpecArena.Waves()[0].Enemies.ToArray();

            Assert.That(GroupKinds.For(wave1, 5), Is.EqualTo(new[] { C, C, C, C, C }));
        }

        [Test]
        public void AllTurretWave_GivesAllTurrets()
        {
            WaveEnemy[] wave2 = SpecArena.Waves()[1].Enemies.ToArray();

            Assert.That(GroupKinds.For(wave2, 5), Is.EqualTo(new[] { T, T, T, T, T }));
            Assert.That(GroupKinds.For(wave2, 3), Is.EqualTo(new[] { T, T, T }));
        }

        [Test]
        public void MixedWave_Alternates_ChargerFirst()
        {
            WaveEnemy[] wave3 = SpecArena.Waves()[2].Enemies.ToArray();

            Assert.That(GroupKinds.For(wave3, 5), Is.EqualTo(new[] { C, T, C, T, C }));
        }

        [Test]
        public void MixedWave_EvenSize_SplitsEvenly()
        {
            WaveEnemy[] wave3 = SpecArena.Waves()[2].Enemies.ToArray();

            EnemyKind[] kinds = GroupKinds.For(wave3, 6);

            Assert.That(kinds.Length, Is.EqualTo(6));
            Assert.That(kinds.Count(k => k == C), Is.EqualTo(3));
            Assert.That(kinds.Count(k => k == T), Is.EqualTo(3));
            Assert.That(GroupKinds.For(wave3, 4), Is.EqualTo(new[] { C, T, C, T }));
        }

        [Test]
        public void For_RejectsEmptyFirstGroupOrSizeBelowOne()
        {
            WaveEnemy[] wave1 = SpecArena.Waves()[0].Enemies.ToArray();
            Assert.Throws<ArgumentException>(() => GroupKinds.For(new WaveEnemy[0], 3));
            Assert.Throws<ArgumentNullException>(() => GroupKinds.For(null, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupKinds.For(wave1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => GroupKinds.For(wave1, -1));
        }
    }
}
