using System.Collections.Generic;
using System.Linq;
using Dashblade.Combat;
using Dashblade.Display;
using Dashblade.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: the arena's art follows Docs/ArtStyle.md and is shown without changing what is solid.</summary>
    public sealed class ArenaArtAssetTests
    {
        private const string SpriteFolder = "Assets/_Game/Art/Sprites/";
        private const string PrefabFolder = "Assets/_Game/Prefabs/";
        private const string ScenePath = "Assets/_Game/Scenes/Arena.unity";

        [TestCase("arena_background", 4096, 2304, 4096, false)]
        [TestCase("wall_tile", 512, 128, 2048, true)]
        [TestCase("door", 128, 256, 2048, false)]
        [TestCase("pillar_1", 256, 256, 2048, false)]
        [TestCase("pillar_2", 256, 256, 2048, false)]
        [TestCase("pillar_3", 256, 256, 2048, false)]
        [TestCase("lantern", 96, 96, 2048, false)]
        [TestCase("lantern_glow", 384, 384, 2048, false)]
        [TestCase("warning_lane", 128, 128, 2048, true)]
        [TestCase("warning_bar", 128, 128, 2048, true)]
        [TestCase("fx_slash", 192, 192, 2048, false)]
        [TestCase("fx_spark", 32, 16, 2048, false)]
        public void Sprite_HasTheStyleGuideImportSettings(string file, int width, int height, int maxSize, bool repeats)
        {
            Sprite sprite = LoadSprite(file);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SpriteFolder + file + ".png");
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            Assert.That(sprite.texture.width, Is.EqualTo(width), "Width");
            Assert.That(sprite.texture.height, Is.EqualTo(height), "Height");
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(128f), "Pixels Per Unit");
            Assert.That(sprite.pivot, Is.EqualTo(new Vector2(width / 2f, height / 2f)), "Pivot in the centre");
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), "Texture Type");
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), "Sprite Mode");
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), "Filter Mode");
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), "Compression");
            Assert.That(importer.alphaIsTransparency, Is.True, "Alpha Is Transparency");
            Assert.That(importer.mipmapEnabled, Is.True, "Generate Mipmaps");
            Assert.That(importer.maxTextureSize, Is.EqualTo(maxSize), "Max Size");
            if (repeats)
            {
                Assert.That(settings.spriteMeshType, Is.EqualTo(SpriteMeshType.FullRect), "Mesh Type");
            }
        }

        [Test]
        public void Prefabs_ShowTheirSprites()
        {
            var lane = LoadPrefab("Charger").GetComponentInChildren<ChargerLaneView>(true);
            AssertShows(Reference<SpriteRenderer>(lane, "strip"), "warning_lane");
            AssertShows(Reference<SpriteRenderer>(lane, "bar"), "warning_bar");
            AssertShows(LoadPrefab("SlashArc").GetComponent<SpriteRenderer>(), "fx_slash");
            AssertShows(Reference<SpriteRenderer>(LoadPrefab("HitSparks").GetComponent<HitSparksView>(), "shard"), "fx_spark");
        }

        [Test]
        public void Pillar_HasThreePatterns_AtTheRightSize()
        {
            GameObject pillar = LoadPrefab("Pillar");
            var look = pillar.GetComponentInChildren<PillarLook>(true);
            Assert.That(look != null, Is.True, "No PillarLook on the Pillar prefab.");

            using (var serialized = new SerializedObject(look))
            {
                SerializedProperty patterns = serialized.FindProperty("patterns");
                var sprites = Enumerable.Range(0, patterns.arraySize).Select(i => patterns.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
                Assert.That(sprites, Is.EquivalentTo(new Object[] { LoadSprite("pillar_1"), LoadSprite("pillar_2"), LoadSprite("pillar_3") }), "Patterns");
            }

            var picture = look.GetComponent<SpriteRenderer>();
            Assert.That(picture.color, Is.EqualTo(Color.white), "Colour");
            Assert.That(picture.sortingOrder, Is.EqualTo(0), "Order in Layer");
            AssertSize(picture, new Vector2(2f, 2f));
            Assert.That(Enabled(pillar.GetComponentsInChildren<SpriteRenderer>(true)), Is.EqualTo(new[] { picture }), "Only the art is drawn");
        }

        [Test]
        public void Arena_ShowsItsFloor()
        {
            WithArena(roots =>
            {
                SpriteRenderer floor = Showing(roots, "arena_background").Single();
                AssertSize(floor, new Vector2(32f, 18f));
                AssertAt(floor, Vector2.zero);
                Assert.That(floor.sortingOrder, Is.EqualTo(-10), "Order in Layer");
                Assert.That(floor.GetComponentsInChildren<Collider2D>(true), Is.Empty, "The floor must not be solid.");
            });
        }

        [Test]
        public void Arena_ShowsItsArt()
        {
            WithArena(roots =>
            {
                SpriteRenderer[] walls = Showing(roots, "wall_tile");
                AssertPlaces(walls, new Vector2(0f, 9.5f), new Vector2(0f, -9.5f), new Vector2(-16.5f, 0f), new Vector2(16.5f, 0f));
                foreach (SpriteRenderer wall in walls)
                {
                    bool side = Mathf.Abs(wall.transform.position.x) > 1f;
                    Assert.That(wall.drawMode, Is.EqualTo(SpriteDrawMode.Tiled), "Walls repeat their blocks");

                    // Unity reports 1.00000024 for an object turned by 90 degrees.
                    Assert.That(Vector3.Distance(wall.transform.lossyScale, Vector3.one), Is.LessThanOrEqualTo(0.0001f), "Walls are not stretched");
                    AssertSize(wall, side ? new Vector2(1f, 18f) : new Vector2(34f, 1f));
                    Assert.That(wall.sortingOrder, Is.EqualTo(0), "Wall order");
                }

                SpriteRenderer[] doors = Showing(roots, "door");
                AssertPlaces(doors, new Vector2(-16.5f, 0f));
                AssertSize(doors[0], new Vector2(1f, 2f));
                Assert.That(doors[0].sortingOrder, Is.EqualTo(1), "Door order");

                Vector2[] lanternPlaces =
                {
                    new Vector2(-8f, 9.5f), new Vector2(8f, 9.5f), new Vector2(-8f, -9.5f), new Vector2(8f, -9.5f),
                    new Vector2(-16.5f, 5f), new Vector2(-16.5f, -5f), new Vector2(16.5f, 5f), new Vector2(16.5f, -5f),
                };
                SpriteRenderer[] lanterns = Showing(roots, "lantern");
                AssertPlaces(lanterns, lanternPlaces);
                Assert.That(lanterns.Select(l => l.sortingOrder), Is.All.EqualTo(1), "Lantern order");

                SpriteRenderer[] glows = Showing(roots, "lantern_glow");
                AssertPlaces(glows, lanternPlaces);
                foreach (SpriteRenderer glow in glows)
                {
                    AssertSize(glow, new Vector2(3f, 3f));
                    Assert.That(glow.sortingOrder, Is.EqualTo(-5), "Glow order");

                    // The image is a half circle that shines to its right.
                    Vector2 place = glow.transform.position;
                    Vector2 inwards = Mathf.Abs(place.x) > 16f ? new Vector2(-Mathf.Sign(place.x), 0f) : new Vector2(0f, -Mathf.Sign(place.y));
                    Assert.That(Vector2.Dot(glow.transform.right, inwards), Is.EqualTo(1f).Within(0.001f), $"The glow at {place} shines onto the floor");
                }

                foreach (SpriteRenderer art in walls.Concat(doors).Concat(lanterns).Concat(glows))
                {
                    Assert.That(art.color, Is.EqualTo(Color.white), $"{art.name} colour");
                    Assert.That(art.GetComponentsInChildren<Collider2D>(true), Is.Empty, $"{art.name} must only be a picture.");
                }

                // The grey blocks behind the art are switched off.
                foreach (BoxCollider2D solid in Find<BoxCollider2D>(roots))
                {
                    Assert.That(solid.GetComponent<SpriteRenderer>().enabled, Is.False, $"{solid.name} still draws its old block");
                }

                Camera camera = Find<Camera>(roots).Single(c => c.CompareTag("MainCamera"));
                Assert.That(ColorUtility.ToHtmlStringRGB(camera.backgroundColor), Is.EqualTo("0D0F16"), "Camera colour");
            });
        }

        [Test]
        public void Arena_KeepsItsColliders()
        {
            WithArena(roots =>
            {
                var expected = new Dictionary<string, (Vector2 place, Vector2 size)>
                {
                    { "Wall Top", (new Vector2(0f, 9.5f), new Vector2(34f, 1f)) },
                    { "Wall Bottom", (new Vector2(0f, -9.5f), new Vector2(34f, 1f)) },
                    { "Wall Left", (new Vector2(-16.5f, 0f), new Vector2(1f, 18f)) },
                    { "Wall Right", (new Vector2(16.5f, 0f), new Vector2(1f, 18f)) },
                    { "Door Marker", (new Vector2(-16.5f, 0f), new Vector2(1f, 2f)) },
                };
                BoxCollider2D[] solids = Find<BoxCollider2D>(roots);
                Assert.That(solids.Select(s => s.name), Is.EquivalentTo(expected.Keys), "Solid objects in the scene");
                foreach (BoxCollider2D solid in solids)
                {
                    AssertSolid(solid, expected[solid.name].size);
                    Assert.That((Vector2)solid.transform.position, Is.EqualTo(expected[solid.name].place), $"{solid.name} place");
                }
            });

            GameObject pillar = LoadPrefab("Pillar");
            AssertSolid(pillar.GetComponentsInChildren<Collider2D>(true).Single() as BoxCollider2D, new Vector2(2f, 2f));
            Assert.That(pillar.GetComponent<BoxCollider2D>() != null, Is.True, "The pillar's collider is on its root.");
        }

        private static void AssertSolid(BoxCollider2D solid, Vector2 size)
        {
            Assert.That(solid.enabled && !solid.isTrigger, Is.True, $"{solid.name} is solid");
            Assert.That(solid.offset, Is.EqualTo(Vector2.zero), $"{solid.name} offset");
            Assert.That(Vector2.Scale(solid.size, solid.transform.lossyScale), Is.EqualTo(size), $"{solid.name} size");
            Assert.That(solid.transform.rotation, Is.EqualTo(Quaternion.identity), $"{solid.name} rotation");
        }

        private static void WithArena(System.Action<GameObject[]> check)
        {
            Scene scene = EditorSceneManager.OpenPreviewScene(ScenePath);
            try
            {
                check(scene.GetRootGameObjects());
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static T[] Find<T>(GameObject[] roots) where T : Component
        {
            return roots.SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
        }

        private static IEnumerable<SpriteRenderer> Enabled(IEnumerable<SpriteRenderer> sprites)
        {
            return sprites.Where(s => s.enabled);
        }

        private static SpriteRenderer[] Showing(GameObject[] roots, string file)
        {
            Sprite sprite = LoadSprite(file);
            return Enabled(Find<SpriteRenderer>(roots)).Where(s => s.sprite == sprite && s.gameObject.activeInHierarchy).ToArray();
        }

        private static void AssertPlaces(SpriteRenderer[] sprites, params Vector2[] places)
        {
            Assert.That(sprites.Length, Is.EqualTo(places.Length), "How many are shown");
            foreach (Vector2 place in places)
            {
                Assert.That(sprites.Count(s => Vector2.Distance(s.transform.position, place) < 0.001f), Is.EqualTo(1), $"One at {place}");
            }
        }

        private static void AssertAt(SpriteRenderer sprite, Vector2 place)
        {
            Assert.That(Vector2.Distance(sprite.transform.position, place), Is.LessThan(0.001f), $"{sprite.name} place");
        }

        /// <summary>The size the sprite covers in the world, its rotation included.</summary>
        private static void AssertSize(SpriteRenderer sprite, Vector2 size)
        {
            Vector2 own = sprite.drawMode == SpriteDrawMode.Simple ? (Vector2)sprite.sprite.bounds.size : sprite.size;
            Vector3 covers = sprite.transform.TransformVector(own);
            Assert.That(Mathf.Abs(covers.x), Is.EqualTo(size.x).Within(0.001f), $"{sprite.name} width");
            Assert.That(Mathf.Abs(covers.y), Is.EqualTo(size.y).Within(0.001f), $"{sprite.name} height");
        }

        private static void AssertShows(SpriteRenderer sprite, string file)
        {
            Assert.That(sprite.sprite, Is.SameAs(LoadSprite(file)), $"{sprite.name} sprite");
            Assert.That(sprite.color, Is.EqualTo(Color.white), $"{sprite.name} colour (white shows the art's own colours)");
        }

        private static T Reference<T>(Object owner, string field) where T : Object
        {
            using (var serialized = new SerializedObject(owner))
            {
                var value = serialized.FindProperty(field).objectReferenceValue as T;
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
    }
}
