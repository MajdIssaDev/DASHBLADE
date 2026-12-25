using System.Reflection;
using System.Text.RegularExpressions;
using Dashblade.Combat;
using Dashblade.Display;
using Dashblade.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// F08b edge case: with a sprite, prefab or config missing, everything else still works and the Console names the
    /// missing field. Edit Mode never calls Awake, so these tests call it themselves.
    /// </summary>
    public sealed class MissingReferenceTests
    {
        private const string PrefabFolder = "Assets/_Game/Prefabs/";

        private GameObject instance;
        private ScriptableObject config;

        [TearDown]
        public void RemoveWhatTheTestMade()
        {
            foreach (FadingSpriteView picture in Pictures())
            {
                Object.DestroyImmediate(picture.gameObject);
            }

            if (instance != null)
            {
                Object.DestroyImmediate(instance);
            }

            if (config != null)
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void Lane_WithoutItsConfig_StillShowsTheWarning()
        {
            var lane = Create("Charger").GetComponentInChildren<ChargerLaneView>(true);
            SetReference(lane, "config", null);

            ExpectError("Config");
            Call(lane, "Awake");
            lane.Show(Vector2.zero, Vector2.right, 6.4f, 1f, 0.5f);

            Assert.That(lane.enabled, Is.True, "Still runs, or it would never fade in");
            Assert.That(Reference<SpriteRenderer>(lane, "strip").enabled, Is.True, "Strip");
            Assert.That(Reference<SpriteRenderer>(lane, "bar").enabled, Is.True, "Bar");
        }

        [TestCase("strip", "bar", "Strip")]
        [TestCase("bar", "strip", "Bar")]
        public void Lane_WithoutOnePart_StillShowsTheOther(string missing, string other, string named)
        {
            var lane = Create("Charger").GetComponentInChildren<ChargerLaneView>(true);
            SetReference(lane, missing, null);

            ExpectError(named);
            Call(lane, "Awake");
            lane.Show(Vector2.zero, Vector2.right, 6.4f, 1f, 0.5f);

            Assert.That(lane.enabled, Is.True, "Still runs, or it would never fade in");
            Assert.That(Reference<SpriteRenderer>(lane, other).enabled, Is.True);
        }

        [TestCase("strip", "Strip")]
        [TestCase("bar", "Bar")]
        public void Lane_NamesThePartWithoutASprite(string part, string named)
        {
            var lane = Create("Charger").GetComponentInChildren<ChargerLaneView>(true);
            Reference<SpriteRenderer>(lane, part).sprite = null;

            ExpectError(named + ".*sprite");
            Call(lane, "Awake");
        }

        [TestCase("Charger")]
        [TestCase("Projectile")]
        public void Target_NamesTheMissingSparksPrefab(string prefab)
        {
            var target = Create(prefab).GetComponent<DashTarget>();
            config = Object.Instantiate(Reference<DeathFadeConfig>(target, "fadeConfig"));
            SetReference(config, "sparksPrefab", null);
            SetReference(target, "fadeConfig", config);

            ExpectError("Sparks Prefab");
            Call(target, "Awake");
        }

        [Test]
        public void DashEffects_WithoutTheAfterimage_StillShowTheSlash()
        {
            DashEffectsView effects = EffectsWithout("afterimagePrefab");

            ExpectError("Afterimage Prefab");
            Call(effects, "Awake");
            Call(effects, "OnTargetStruck");

            Assert.That(effects.enabled, Is.True, "Still listens to the dash");
            Assert.That(Pictures().Length, Is.EqualTo(1), "Slash arcs");
        }

        [Test]
        public void DashEffects_WithoutTheSlash_StayOn()
        {
            DashEffectsView effects = EffectsWithout("slashPrefab");

            ExpectError("Slash Prefab");
            Call(effects, "Awake");
            Call(effects, "OnTargetStruck");

            Assert.That(effects.enabled, Is.True, "Still listens to the dash");
            Assert.That(Pictures().Length, Is.EqualTo(0), "Slash arcs");
        }

        [Test]
        public void DashEffects_NameTheMissingConfig()
        {
            var effects = Create("Player").GetComponent<DashEffectsView>();
            SetReference(effects, "config", null);

            ExpectError("Dash ?Effects ?Config");
            Call(effects, "Awake");

            Assert.That(effects.enabled, Is.False, "Nothing to show without any numbers");
        }

        [Test]
        public void Picture_NamesItsMissingSprite()
        {
            instance = new GameObject("Picture", typeof(SpriteRenderer), typeof(FadingSpriteView));

            ExpectError("sprite");
            instance.GetComponent<FadingSpriteView>().Play(Color.white, 1f);
        }

        [Test]
        public void Sparks_NameTheShardsMissingSprite()
        {
            var sparks = Create("HitSparks").GetComponent<HitSparksView>();
            Reference<SpriteRenderer>(sparks, "shard").sprite = null;

            ExpectError("Shard.*sprite");
            sparks.Play(SparkBurst.ForTarget(true, 8, 4, 0.3f, 1.5f, 0f), 0.25f);
        }

        [Test]
        public void Pillar_WithEmptyPatterns_KeepsItsPicture()
        {
            var look = Create("Pillar").GetComponentInChildren<PillarLook>(true);
            using (var serialized = new SerializedObject(look))
            {
                SerializedProperty patterns = serialized.FindProperty("patterns");
                for (int i = 0; i < patterns.arraySize; i++)
                {
                    patterns.GetArrayElementAtIndex(i).objectReferenceValue = null;
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            ExpectError("Patterns");
            Call(look, "Awake");

            Assert.That(look.GetComponent<SpriteRenderer>().sprite != null, Is.True, "Picture");
        }

        private static void ExpectError(string named) => LogAssert.Expect(LogType.Error, new Regex(named));

        private static FadingSpriteView[] Pictures() =>
            Object.FindObjectsByType<FadingSpriteView>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        private DashEffectsView EffectsWithout(string prefabField)
        {
            var effects = Create("Player").GetComponent<DashEffectsView>();
            config = Object.Instantiate(Reference<DashEffectsConfig>(effects, "config"));
            SetReference(config, prefabField, null);
            SetReference(effects, "config", config);
            return effects;
        }

        private GameObject Create(string prefab)
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + prefab + ".prefab");
            Assert.That(root != null, Is.True, $"No prefab {prefab}.");
            instance = Object.Instantiate(root);
            return instance;
        }

        private static void Call(Component component, string method)
        {
            MethodInfo found = component.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(found, Is.Not.Null, $"No method '{method}' on {component.GetType().Name}.");
            found.Invoke(component, null);
        }

        private static void SetReference(Object owner, string field, Object value)
        {
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                property.objectReferenceValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static T Reference<T>(Object owner, string field) where T : Object
        {
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                var value = property.objectReferenceValue as T;
                Assert.That(value != null, Is.True, $"'{field}' on {owner.GetType().Name} is empty.");
                return value;
            }
        }
    }
}
