using Dashblade.Combat;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: the real DashEffectsConfig asset holds the spec values, and its pictures are only pictures.</summary>
    public sealed class DashEffectsConfigAssetTests
    {
        private const string ConfigPath = "Assets/_Game/Config/DashEffectsConfig.asset";

        // Under the warnings (-2, -1) and above the floor, so an effect can never hide a warning.
        private const int EffectsOrder = -3;

        [Test]
        public void Asset_HasTheSpecValues()
        {
            DashEffectsConfig config = Load();
            Assert.That(config.AfterimageSpacing, Is.EqualTo(1f), "Afterimage Spacing");
            Assert.That(config.AfterimageTime, Is.EqualTo(0.25f), "Afterimage Time");
            Assert.That(ColorUtility.ToHtmlStringRGBA(config.AfterimageColour), Is.EqualTo("2DE2E6FF"), "Afterimage Colour");
            Assert.That(config.SlashTime, Is.EqualTo(0.15f), "Slash Time");
            Assert.That(config.AfterimagePrefab != null, Is.True, "Afterimage Prefab is empty.");
            Assert.That(config.SlashPrefab != null, Is.True, "Slash Prefab is empty.");
        }

        [Test]
        public void Effects_AreUnderTheWarnings_AndHitNothing()
        {
            DashEffectsConfig config = Load();
            foreach (FadingSpriteView view in new[] { config.AfterimagePrefab, config.SlashPrefab })
            {
                Assert.That(view != null, Is.True, "An effect prefab is empty.");
                Assert.That(view.GetComponent<SpriteRenderer>().sortingOrder, Is.EqualTo(EffectsOrder), $"{view.name} order");
                Assert.That(view.GetComponentsInChildren<Collider2D>(true), Is.Empty, $"{view.name} must only be a picture.");
            }
        }

        [Test]
        public void Afterimage_IsTheHerosShape_InOneFlatColour()
        {
            FadingSpriteView prefab = Load().AfterimagePrefab;
            Assert.That(prefab != null, Is.True, "Afterimage Prefab is empty.");
            var sprite = prefab.GetComponent<SpriteRenderer>();
            Assert.That(sprite.sprite, Is.SameAs(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Sprites/player_idle.png")), "Sprite");
            Assert.That(sprite.sharedMaterial.shader.name, Is.EqualTo("Dashblade/Sprite Flash"), "Material");
        }

        [Test]
        public void Player_ShowsTheEffects()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            Assert.That(player.TryGetComponent(out DashEffectsView view), Is.True, "No DashEffectsView on the Player prefab.");
            using (var serialized = new SerializedObject(view))
            {
                Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(Load()), "Config");
            }
        }

        private static DashEffectsConfig Load()
        {
            var config = AssetDatabase.LoadAssetAtPath<DashEffectsConfig>(ConfigPath);
            Assert.That(config != null, Is.True, $"No {nameof(DashEffectsConfig)} at {ConfigPath}.");
            return config;
        }
    }
}
