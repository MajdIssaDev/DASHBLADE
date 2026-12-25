using Dashblade.Combat;
using Dashblade.Display;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08a: the actor sprites follow Docs/ArtStyle.md and the prefabs show them, with colliders and sizes unchanged.</summary>
    public sealed class ActorArtAssetTests
    {
        private const string SpriteFolder = "Assets/_Game/Art/Sprites/";
        private const string PrefabFolder = "Assets/_Game/Prefabs/";

        [TestCase("player_idle", 192)]
        [TestCase("enemy_charger", 192)]
        [TestCase("enemy_turret", 192)]
        [TestCase("player_gem", 32)]
        [TestCase("projectile", 128)]
        public void Sprite_HasTheStyleGuideImportSettings(string file, int size)
        {
            Sprite sprite = LoadSprite(file);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SpriteFolder + file + ".png");

            Assert.That(sprite.texture.width, Is.EqualTo(size), "Width");
            Assert.That(sprite.texture.height, Is.EqualTo(size), "Height");
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(128f), "Pixels Per Unit");
            Assert.That(sprite.pivot, Is.EqualTo(new Vector2(size / 2f, size / 2f)), "Pivot in the centre");
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), "Texture Type");
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), "Sprite Mode");
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), "Filter Mode");
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), "Compression");
            Assert.That(importer.alphaIsTransparency, Is.True, "Alpha Is Transparency");
            Assert.That(importer.mipmapEnabled, Is.True, "Generate Mipmaps");
            Assert.That(importer.maxTextureSize, Is.EqualTo(2048), "Max Size");
        }

        [TestCase("Player", "player_idle")]
        [TestCase("Charger", "enemy_charger")]
        [TestCase("Turret", "enemy_turret")]
        [TestCase("Projectile", "projectile")]
        public void Prefab_ShowsItsSprite_WithoutTint(string prefab, string file)
        {
            SpriteRenderer body = Body(LoadPrefab(prefab));
            Assert.That(body.color, Is.EqualTo(Color.white), "Colour (white shows the art's own colours)");
            Assert.That(body.sprite, Is.SameAs(LoadSprite(file)), "Sprite");
        }

        [Test]
        public void DashGem_IsCyanWhenReady_AndStoneWhenNot()
        {
            GameObject player = LoadPrefab("Player");
            var indicator = player.GetComponentInChildren<DashReadyIndicator>(true);
            Assert.That(indicator != null, Is.True, "No DashReadyIndicator on the Player prefab.");

            var gem = Reference<SpriteRenderer>(indicator, "target");
            Assert.That(gem, Is.SameAs(Reference<SpriteRenderer>(player.GetComponent<PlayerHealth>(), "noseSprite")), "The gem fades with the hero.");
            using (var serialized = new SerializedObject(indicator))
            {
                Assert.That(Hex(serialized.FindProperty("readyColor").colorValue), Is.EqualTo("2DE2E6FF"), "Ready colour");
                Assert.That(Hex(serialized.FindProperty("notReadyColor").colorValue), Is.EqualTo("5A6480FF"), "Not-ready colour");
            }

            Assert.That(gem.transform.localScale, Is.EqualTo(Vector3.one), "Scale");
            Assert.That(gem.transform.localPosition, Is.EqualTo(new Vector3(0.19f, 0f, 0f)), "Position");
            Assert.That(gem.sprite, Is.SameAs(LoadSprite("player_gem")), "Sprite");
        }

        [TestCase("Player", 1f)]
        [TestCase("Charger", 1f)]
        [TestCase("Turret", 1f)]
        [TestCase("Projectile", 0.4f)]
        public void Prefab_KeepsItsColliderAndScale(string prefab, float scale)
        {
            GameObject root = LoadPrefab(prefab);
            Assert.That(root.TryGetComponent(out CircleCollider2D circle), Is.True, "No CircleCollider2D.");
            Assert.That(circle.radius, Is.EqualTo(0.5f), "Radius");
            Assert.That(circle.offset, Is.EqualTo(Vector2.zero), "Offset");
            Assert.That(root.transform.localScale, Is.EqualTo(new Vector3(scale, scale, 1f)), "Root scale");

            Transform body = Body(root).transform;
            if (body != root.transform)
            {
                Assert.That(body.localScale, Is.EqualTo(Vector3.one), "Body scale");
                Assert.That(body.localPosition, Is.EqualTo(Vector3.zero), "Body position");
            }
        }

        private static SpriteRenderer Body(GameObject prefab)
        {
            return prefab.TryGetComponent(out PlayerHealth health)
                ? Reference<SpriteRenderer>(health, "bodySprite")
                : Reference<SpriteRenderer>(prefab.GetComponent<DashTarget>(), "sprite");
        }

        private static T Reference<T>(Object owner, string field) where T : Object
        {
            Assert.That(owner != null, Is.True, $"Nothing holds '{field}'.");
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                var value = property.objectReferenceValue as T;
                Assert.That(value != null, Is.True, $"'{field}' on {owner.GetType().Name} is empty.");
                return value;
            }
        }

        private static Sprite LoadSprite(string file)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + file + ".png");
            Assert.That(sprite != null, Is.True, $"No sprite at {SpriteFolder}{file}.png.");
            return sprite;
        }

        private static GameObject LoadPrefab(string prefab)
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + prefab + ".prefab");
            Assert.That(root != null, Is.True, $"No prefab {prefab}.");
            return root;
        }

        private static string Hex(Color colour)
        {
            return ColorUtility.ToHtmlStringRGBA(colour);
        }
    }
}
