using System;
using System.Reflection;
using Dashblade.Waves;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// Spawn Grid Step is at least 0.1 (run-length fix, review finding 1): a smaller step would stall every group spawn
    /// or fail to allocate the grid, so it is a config error, and the Inspector does not go below 0.1.
    /// </summary>
    public sealed class SpawnGridStepFloorTests
    {
        private static SpawnRules RulesWithStep(float gridStep) =>
            new SpawnRules(-14f, 14f, -7f, 7f, 6f, 3f, 3f, gridStep);

        [Test]
        public void SpawnRules_RejectsGridStepBelowATenth()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RulesWithStep(0.09f));
            Assert.Throws<ArgumentOutOfRangeException>(() => RulesWithStep(0.01f));
            Assert.Throws<ArgumentOutOfRangeException>(() => RulesWithStep(0.001f));

            // The floor itself is allowed.
            Assert.DoesNotThrow(() => RulesWithStep(0.1f));
        }

        [Test]
        public void WaveConfig_SpawnGridStep_HasInspectorMinimumOfATenth()
        {
            FieldInfo field = typeof(WaveConfig).GetField("spawnGridStep", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, "WaveConfig has no private field spawnGridStep.");

            var min = field.GetCustomAttribute<MinAttribute>();
            Assert.That(min, Is.Not.Null, "spawnGridStep has no [Min] attribute.");
            Assert.That(min.min, Is.EqualTo(0.1f));
        }
    }
}
