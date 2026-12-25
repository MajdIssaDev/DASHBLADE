using Dashblade.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: the Charger's lane repeats its pattern instead of stretching it, and the Turret's ring has an ink edge.</summary>
    public sealed class WarningViewTests
    {
        private const string PrefabFolder = "Assets/_Game/Prefabs/";

        [Test]
        public void Lane_RepeatsItsPattern_AndKeepsItsSize()
        {
            GameObject charger = Object.Instantiate(LoadPrefab("Charger"));
            try
            {
                var lane = charger.GetComponentInChildren<ChargerLaneView>(true);
                lane.Show(new Vector2(2f, 3f), Vector2.up, 6.4f, 1f, 0.5f);

                AssertTiled(Reference<SpriteRenderer>(lane, "strip"), new Vector2(6.4f, 1f), new Vector2(2f, 6.2f));
                AssertTiled(Reference<SpriteRenderer>(lane, "bar"), new Vector2(3.2f, 1f), new Vector2(2f, 4.6f));
            }
            finally
            {
                Object.DestroyImmediate(charger);
            }
        }

        [TestCase("strip", -2)]
        [TestCase("bar", -1)]
        public void ChargerLane_IsTiled(string field, int order)
        {
            var lane = LoadPrefab("Charger").GetComponentInChildren<ChargerLaneView>(true);
            var sprite = Reference<SpriteRenderer>(lane, field);
            Assert.That(sprite.drawMode, Is.EqualTo(SpriteDrawMode.Tiled), "Draw Mode");
            Assert.That(sprite.sortingOrder, Is.EqualTo(order), "Order in Layer");
        }

        [TestCase("strip")]
        [TestCase("bar")]
        public void ChargerLane_FadesAtBothEnds(string field)
        {
            var lane = LoadPrefab("Charger").GetComponentInChildren<ChargerLaneView>(true);
            Material material = Reference<SpriteRenderer>(lane, field).sharedMaterial;
            Assert.That(material.shader.name, Is.EqualTo("Dashblade/Lane Fade"), "Shader");
            Assert.That(ShaderUtil.ShaderHasError(material.shader), Is.False, "Shader compiles");
            Assert.That(material.GetFloat("_FadeStart"), Is.EqualTo(0.5f), "Starts at the Charger's edge");
            Assert.That(material.GetFloat("_FadeLength"), Is.EqualTo(2f), "Units until the lane is fully shown");
            Assert.That(material.GetFloat("_EndFadeLength"), Is.EqualTo(0.75f), "Units over which it fades at the wall");
        }

        [Test]
        public void Lane_TellsTheFadeWhereItStarts()
        {
            GameObject charger = Object.Instantiate(LoadPrefab("Charger"));
            try
            {
                var lane = charger.GetComponentInChildren<ChargerLaneView>(true);
                lane.Show(Vector2.zero, Vector2.right, 6.4f, 1f, 0.5f);

                // The fade runs from the start of each sprite, so it needs each sprite's own length.
                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "strip"), "_SpriteLength"), Is.EqualTo(6.4f).Within(0.0001f), "Strip");
                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "bar"), "_SpriteLength"), Is.EqualTo(3.2f).Within(0.0001f), "Bar");

                // The fade at the wall belongs to the whole lane, so the bar's growing end stays sharp.
                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "strip"), "_LaneLength"), Is.EqualTo(6.4f).Within(0.0001f), "Strip, whole lane");
                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "bar"), "_LaneLength"), Is.EqualTo(6.4f).Within(0.0001f), "Bar, whole lane");
            }
            finally
            {
                Object.DestroyImmediate(charger);
            }
        }

        [Test]
        public void TurretRing_HasAnInkEdgeBehindIt()
        {
            var ring = LoadPrefab("Turret").GetComponentInChildren<TurretRingView>(true);
            var line = ring.GetComponent<LineRenderer>();
            Assert.That(line.widthMultiplier, Is.EqualTo(0.1f).Within(0.0001f), "Ring thickness");
            Assert.That(ColorUtility.ToHtmlStringRGBA(line.startColor), Is.EqualTo("FF8A1FFF"), "Ring colour (start)");
            Assert.That(ColorUtility.ToHtmlStringRGBA(line.endColor), Is.EqualTo("FF8A1FFF"), "Ring colour (end)");

            // The style's outline is 7 px at 128 px per unit, on both sides of the ring.
            var edge = Reference<LineRenderer>(ring, "edge");
            Assert.That(edge.widthMultiplier, Is.EqualTo(0.1f + 2f * 7f / 128f).Within(0.001f), "Edge thickness");
            Assert.That(ColorUtility.ToHtmlStringRGBA(edge.startColor), Is.EqualTo("0D0F16FF"), "Edge colour (start)");
            Assert.That(ColorUtility.ToHtmlStringRGBA(edge.endColor), Is.EqualTo("0D0F16FF"), "Edge colour (end)");
            Assert.That(edge.sortingOrder, Is.EqualTo(line.sortingOrder - 1), "The edge is behind the ring");
            Assert.That(edge.sharedMaterial, Is.SameAs(line.sharedMaterial), "Material");
        }

        [Test]
        public void ChargerLane_AppearsAndDisappearsIn015Seconds()
        {
            var lane = LoadPrefab("Charger").GetComponentInChildren<ChargerLaneView>(true);
            Assert.That(Reference<ChargerConfig>(lane, "config").LaneFadeTime, Is.EqualTo(0.15f));
        }

        [Test]
        public void Lane_StaysInPlaceWhenTheWarningEnds_SoItCanFadeOut()
        {
            GameObject charger = Object.Instantiate(LoadPrefab("Charger"));
            try
            {
                var lane = charger.GetComponentInChildren<ChargerLaneView>(true);
                lane.Show(new Vector2(2f, 3f), Vector2.up, 6.4f, 1f, 0.5f);
                lane.Hide();

                AssertTiled(Reference<SpriteRenderer>(lane, "strip"), new Vector2(6.4f, 1f), new Vector2(2f, 6.2f));
                AssertTiled(Reference<SpriteRenderer>(lane, "bar"), new Vector2(3.2f, 1f), new Vector2(2f, 4.6f));
            }
            finally
            {
                Object.DestroyImmediate(charger);
            }
        }

        [TestCase(1f, 0.5f)]
        [TestCase(2f, 1f)]
        public void Lane_StartsAtTheChargersEdge_WhateverItsSize(float width, float edge)
        {
            GameObject charger = Object.Instantiate(LoadPrefab("Charger"));
            try
            {
                var lane = charger.GetComponentInChildren<ChargerLaneView>(true);
                lane.Show(Vector2.zero, Vector2.right, 6.4f, width, 0.5f);

                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "strip"), "_FadeStart"), Is.EqualTo(edge).Within(0.0001f), "Strip");
                Assert.That(ShaderValue(Reference<SpriteRenderer>(lane, "bar"), "_FadeStart"), Is.EqualTo(edge).Within(0.0001f), "Bar");
            }
            finally
            {
                Object.DestroyImmediate(charger);
            }
        }

        private static float ShaderValue(SpriteRenderer sprite, string property)
        {
            var block = new MaterialPropertyBlock();
            sprite.GetPropertyBlock(block);
            return block.GetFloat(property);
        }

        private static void AssertTiled(SpriteRenderer sprite, Vector2 size, Vector2 centre)
        {
            Assert.That(sprite.enabled, Is.True, $"{sprite.name} is shown");
            Assert.That(sprite.transform.localScale, Is.EqualTo(Vector3.one), $"{sprite.name} is not stretched");
            Assert.That(sprite.size.x, Is.EqualTo(size.x).Within(0.0001f), $"{sprite.name} length");
            Assert.That(sprite.size.y, Is.EqualTo(size.y).Within(0.0001f), $"{sprite.name} width");
            Assert.That(Vector2.Distance(sprite.transform.position, centre), Is.LessThan(0.0001f), $"{sprite.name} centre");
        }

        private static GameObject LoadPrefab(string prefab)
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + prefab + ".prefab");
            Assert.That(root != null, Is.True, $"No prefab {prefab}.");
            return root;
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
