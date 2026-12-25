using Dashblade.Combat;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>The real DeathFadeConfig asset holds the spec values (F02 Fade Time, F09 flash and shockwave values).</summary>
    public sealed class DeathFadeConfigAssetTests
    {
        private const string DeathFadeConfigPath = "Assets/_Game/Config/DeathFadeConfig.asset";

        private static DeathFadeConfig Load()
        {
            var config = AssetDatabase.LoadAssetAtPath<DeathFadeConfig>(DeathFadeConfigPath);
            Assert.That(config, Is.Not.Null, $"No {nameof(DeathFadeConfig)} at {DeathFadeConfigPath}.");
            return config;
        }

        [Test]
        public void DeathFadeConfig_HasTheSpecValues()
        {
            DeathFadeConfig config = Load();
            Assert.That(config.FadeTime, Is.EqualTo(0.3f));
            Assert.That(config.FlashTime, Is.EqualTo(0.2f));
            Assert.That(config.FlashColour, Is.EqualTo(new Color(1f, 1f, 1f, 1f)));
        }

        [Test]
        public void FlashValues_AreSavedInTheAsset_NotOnlyTheScriptDefault()
        {
            using (var serialized = new SerializedObject(Load()))
            {
                SerializedProperty flashTime = serialized.FindProperty("flashTime");
                Assert.That(flashTime, Is.Not.Null);
                Assert.That(flashTime.displayName, Is.EqualTo("Flash Time"));

                SerializedProperty flashColour = serialized.FindProperty("flashColour");
                Assert.That(flashColour, Is.Not.Null);
                Assert.That(flashColour.displayName, Is.EqualTo("Flash Colour"));
            }

            string text = System.IO.File.ReadAllText(DeathFadeConfigPath);
            Assert.That(text, Does.Contain("flashTime: 0.2"));
            Assert.That(text, Does.Contain("flashColour: {r: 1, g: 1, b: 1, a: 1}"));
        }

        [Test]
        public void FlashMaterial_IsSet_AndUsesTheSpriteFlashShader()
        {
            Material material = Load().FlashMaterial;
            Assert.That(material != null, Is.True, "Flash Material is empty: coloured sprites would not flash white.");
            Assert.That(material.shader.name, Is.EqualTo("Dashblade/Sprite Flash"));
            Assert.That(ShaderUtil.ShaderHasError(material.shader), Is.False, "The flash shader has compile errors.");
        }

        [Test]
        public void Shockwave_HasTheSpecValues()
        {
            DeathFadeConfig config = Load();
            Assert.That(config.ShockwaveTime, Is.EqualTo(0.25f));
            Assert.That(config.ShockwaveStartWidth, Is.EqualTo(1f));
            Assert.That(config.ShockwaveEndWidth, Is.EqualTo(3f));
            Assert.That(config.ShockwaveColour, Is.EqualTo(new Color(1f, 1f, 1f, 1f)));
        }

        [Test]
        public void ShockwaveValues_AreSavedInTheAsset_NotOnlyTheScriptDefault()
        {
            using (var serialized = new SerializedObject(Load()))
            {
                AssertProperty(serialized, "shockwaveTime", "Shockwave Time");
                AssertProperty(serialized, "shockwaveStartWidth", "Shockwave Start Width");
                AssertProperty(serialized, "shockwaveEndWidth", "Shockwave End Width");
                AssertProperty(serialized, "shockwaveColour", "Shockwave Colour");
            }

            string text = System.IO.File.ReadAllText(DeathFadeConfigPath);
            Assert.That(text, Does.Contain("shockwaveTime: 0.25"));
            Assert.That(text, Does.Contain("shockwaveStartWidth: 1"));
            Assert.That(text, Does.Contain("shockwaveEndWidth: 3"));
            Assert.That(text, Does.Contain("shockwaveColour: {r: 1, g: 1, b: 1, a: 1}"));
        }

        [Test]
        public void ShockwavePrefab_IsAssigned()
        {
            const string prefabPath = "Assets/_Game/Prefabs/KillShockwave.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.That(prefab, Is.Not.Null, $"No prefab at {prefabPath}.");
            Assert.That(prefab.TryGetComponent(out KillShockwaveView view), Is.True, $"No {nameof(KillShockwaveView)} on {prefabPath}.");

            DeathFadeConfig config = Load();
            Assert.That(config.ShockwavePrefab, Is.Not.Null);
            Assert.That(config.ShockwavePrefab, Is.SameAs(view));
        }

        [Test]
        public void Sparks_HaveTheSpecValues()
        {
            DeathFadeConfig config = Load();
            Assert.That(config.SparkTime, Is.EqualTo(0.3f), "Spark Time");
            Assert.That(config.SparkDistance, Is.EqualTo(1.5f), "Spark Distance");
            Assert.That(config.EnemySparkCount, Is.EqualTo(8), "Enemy Spark Count");
            Assert.That(config.ShotSparkCount, Is.EqualTo(4), "Shot Spark Count");
            Assert.That(config.EnemySparkLength, Is.EqualTo(0.25f), "Enemy Spark Length");
            Assert.That(config.ShotSparkLength, Is.EqualTo(0.125f), "Shot Spark Length");

            Assert.That(config.SparksPrefab != null, Is.True, "Sparks Prefab is empty.");
            var shard = config.SparksPrefab.GetComponentInChildren<SpriteRenderer>(true);
            Assert.That(shard.sortingOrder, Is.EqualTo(-3), "Sparks are under the warnings");
            Assert.That(config.SparksPrefab.GetComponentsInChildren<Collider2D>(true), Is.Empty, "The sparks must only be a picture.");
        }

        private static void AssertProperty(SerializedObject serialized, string name, string displayName)
        {
            SerializedProperty property = serialized.FindProperty(name);
            Assert.That(property, Is.Not.Null, name);
            Assert.That(property.displayName, Is.EqualTo(displayName), name);
        }
    }
}
