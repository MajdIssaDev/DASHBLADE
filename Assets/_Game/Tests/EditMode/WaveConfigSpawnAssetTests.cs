using System.IO;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;
using UnityEditor;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// The real WaveConfig asset holds the amendment's group-size and spawn values (criterion 10): Extra Per Group 1 to
    /// 2; spawn area x −14 to 14, y −7 to 7; 6 from the player, 3 from pillars, 3 between enemies; grid 0.5.
    /// </summary>
    public sealed class WaveConfigSpawnAssetTests
    {
        private const string WaveConfigPath = "Assets/_Game/Config/WaveConfig.asset";

        // Field name, Inspector name, value as Unity writes it in the asset.
        private static readonly (string field, string displayName, string value)[] Fields =
        {
            ("extraPerGroupMin", "Extra Per Group Min", "1"),
            ("extraPerGroupMax", "Extra Per Group Max", "2"),
            ("spawnMinX", "Spawn Min X", "-14"),
            ("spawnMaxX", "Spawn Max X", "14"),
            ("spawnMinY", "Spawn Min Y", "-7"),
            ("spawnMaxY", "Spawn Max Y", "7"),
            ("spawnMinDistanceFromPlayer", "Spawn Min Distance From Player", "6"),
            ("spawnMinOffsetFromPillars", "Spawn Min Offset From Pillars", "3"),
            ("spawnMinGapBetweenEnemies", "Spawn Min Gap Between Enemies", "3"),
            ("spawnGridStep", "Spawn Grid Step", "0.5"),
        };

        private static WaveConfig Load()
        {
            var config = AssetDatabase.LoadAssetAtPath<WaveConfig>(WaveConfigPath);
            Assert.That(config, Is.Not.Null, $"No {nameof(WaveConfig)} at {WaveConfigPath}.");
            return config;
        }

        [Test]
        public void WaveConfig_HasTheSpecSpawnValues()
        {
            WaveConfig config = Load();
            Assert.That(config.ExtraPerGroupMin, Is.EqualTo(1));
            Assert.That(config.ExtraPerGroupMax, Is.EqualTo(2));

            SpawnRules rules = config.BuildSpawnRules();
            Assert.That(rules, Is.Not.Null);
            Assert.That(rules.MinX, Is.EqualTo(-14f));
            Assert.That(rules.MaxX, Is.EqualTo(14f));
            Assert.That(rules.MinY, Is.EqualTo(-7f));
            Assert.That(rules.MaxY, Is.EqualTo(7f));
            Assert.That(rules.MinDistanceFromPlayer, Is.EqualTo(6f));
            Assert.That(rules.MinOffsetFromPillars, Is.EqualTo(3f));
            Assert.That(rules.MinGapBetweenEnemies, Is.EqualTo(3f));
            Assert.That(rules.GridStep, Is.EqualTo(0.5f));
        }

        [Test]
        public void SpawnValues_AreSavedInTheAsset_NotOnlyTheScriptDefault()
        {
            using (var serialized = new SerializedObject(Load()))
            {
                foreach (var (field, displayName, _) in Fields)
                {
                    SerializedProperty property = serialized.FindProperty(field);
                    Assert.That(property, Is.Not.Null, field);
                    Assert.That(property.displayName, Is.EqualTo(displayName), field);
                    Assert.That(property.tooltip, Is.Not.Empty, $"{field} needs a tooltip");
                }
            }

            string[] lines = File.ReadAllLines(WaveConfigPath).Select(l => l.Trim()).ToArray();
            foreach (var (field, _, value) in Fields)
            {
                Assert.That(lines, Has.Exactly(1).EqualTo($"{field}: {value}"), field);
            }
        }
    }
}
