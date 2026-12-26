using System.Linq;
using Dashblade.Combat;
using Dashblade.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F12: walking is slower while the hero overlaps the body of a killed enemy.</summary>
    public sealed class BodyDragTests
    {
        private const float SpeedOverBody = 0.667f;

        [Test]
        public void Overlapping_GivesTheFactor()
        {
            Assert.That(FactorWithBodiesAt(0.9f), Is.EqualTo(SpeedOverBody));
        }

        [Test]
        public void TwoBodies_GiveTheFactorOnce()
        {
            Assert.That(FactorWithBodiesAt(0.9f, -0.5f), Is.EqualTo(SpeedOverBody));
        }

        [TestCase(1f)]
        [TestCase(1.1f)]
        public void Apart_GivesFullSpeed(float distance)
        {
            Assert.That(FactorWithBodiesAt(distance), Is.EqualTo(1f));
        }

        [Test]
        public void PlayerPrefab_HasBodyDrag()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
            Assert.That(prefab != null, Is.True, "No Player prefab");
            Assert.That(prefab.TryGetComponent(out BodyDrag drag), Is.True, $"No {nameof(BodyDrag)} on the Player prefab");

            using (var serialized = new SerializedObject(drag))
            {
                var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>("Assets/_Game/Config/PlayerConfig.asset");
                Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(config), "Config");
            }
        }

        /// <summary>The factor for bodies that far to the right of the hero. All are 1 unit wide.</summary>
        private static float FactorWithBodiesAt(params float[] distances)
        {
            var hero = new BodyCircle(Vector2.zero, 0.5f);
            BodyCircle[] bodies = distances.Select(x => new BodyCircle(new Vector2(x, 0f), 0.5f)).ToArray();
            return BodyDragRules.Factor(hero, bodies, SpeedOverBody);
        }
    }
}
