using System.IO;
using System.Linq;
using Dashblade.Waves;
using NUnit.Framework;
using UnityEditor;

namespace Dashblade.Tests.EditMode
{
    /// <summary>The real WaveConfig asset holds the run-length fix's group values (criterion 10): Group Pause 2, Group Count 3 for each wave.</summary>
    public sealed class WaveConfigGroupsAssetTests
    {
        private const string WaveConfigPath = "Assets/_Game/Config/WaveConfig.asset";

        private static WaveConfig Load()
        {
            var config = AssetDatabase.LoadAssetAtPath<WaveConfig>(WaveConfigPath);
            Assert.That(config, Is.Not.Null, $"No {nameof(WaveConfig)} at {WaveConfigPath}.");
            return config;
        }

        [Test]
        public void WaveConfig_HasTheSpecGroupValues()
        {
            WaveConfig config = Load();
            Assert.That(config.GroupPause, Is.EqualTo(2f));

            WaveDefinition[] waves = config.BuildWaves();
            Assert.That(waves.Length, Is.EqualTo(3));
            Assert.That(waves.Select(w => w.GroupCount), Is.EqualTo(new[] { 3, 3, 3 }));
        }

        [Test]
        public void GroupValues_AreSavedInTheAsset_NotOnlyTheScriptDefault()
        {
            using (var serialized = new SerializedObject(Load()))
            {
                SerializedProperty groupPause = serialized.FindProperty("groupPause");
                Assert.That(groupPause, Is.Not.Null, "groupPause");
                Assert.That(groupPause.displayName, Is.EqualTo("Group Pause"));

                SerializedProperty groupCount = serialized.FindProperty("waves.Array.data[0].groupCount");
                Assert.That(groupCount, Is.Not.Null, "waves.Array.data[0].groupCount");
                Assert.That(groupCount.displayName, Is.EqualTo("Group Count"));
            }

            string[] lines = File.ReadAllLines(WaveConfigPath).Select(l => l.Trim()).ToArray();
            Assert.That(lines, Has.Some.EqualTo("groupPause: 2"));

            string[] groupCountLines = lines.Where(l => l.StartsWith("groupCount:")).ToArray();
            Assert.That(groupCountLines, Is.EqualTo(new[] { "groupCount: 3", "groupCount: 3", "groupCount: 3" }));
        }
    }
}
