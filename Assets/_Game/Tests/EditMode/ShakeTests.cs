using System.Linq;
using Dashblade.Combat;
using Dashblade.Display;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F12: a kill jolts the picture along the dash, and it is soon still again.</summary>
    public sealed class ShakeTests
    {
        private const float Distance = 0.2f;
        private const float Time = 0.15f;
        private const float Swings = 2f;
        private const float Tolerance = 0.0001f;

        private static readonly Vector2 Dash = new Vector2(0.6f, -0.8f);

        [Test]
        public void StartsAtFullDistance_AlongTheDash()
        {
            Assert.That(Along(Started()), Is.EqualTo(Distance).Within(Tolerance));
            Assert.That(Started().Offset.magnitude, Is.EqualTo(Distance).Within(Tolerance), "nothing sideways");
        }

        [Test]
        public void CameraGoesTheOtherWay_SoThePictureFollowsTheDash()
        {
            ShakeMotion shake = Started();
            Assert.That(Vector2.Dot(shake.CameraOffset, Dash), Is.EqualTo(-Distance).Within(Tolerance));
            Assert.That(shake.CameraOffset, Is.EqualTo(-shake.Offset));
        }

        [Test]
        public void SwingsBothWays()
        {
            ShakeMotion shake = Started();
            shake.Tick(Time * 0.25f);
            Assert.That(Along(shake), Is.EqualTo(-0.75f * Distance).Within(Tolerance), "against the dash");
            shake.Tick(Time * 0.25f);
            Assert.That(Along(shake), Is.EqualTo(0.5f * Distance).Within(Tolerance), "along it again, half as far");
        }

        [Test]
        public void ANewKill_StartsAgain_ButNeverAdds()
        {
            ShakeMotion shake = Started();
            shake.Tick(Time * 0.5f);
            shake.Start(Vector2.up);
            Assert.That(shake.Offset.x, Is.EqualTo(0f).Within(Tolerance), "nothing left of the old shake");
            Assert.That(shake.Offset.y, Is.EqualTo(Distance).Within(Tolerance));

            shake.Start(Vector2.up);
            Assert.That(shake.Offset.y, Is.EqualTo(Distance).Within(Tolerance), "two kills in one frame");
        }

        [Test]
        public void NeverLeavesTheDistance()
        {
            ShakeMotion shake = Started();
            for (int i = 0; i < 40; i++)
            {
                Assert.That(shake.Offset.magnitude, Is.LessThanOrEqualTo(Distance + Tolerance), $"step {i}");
                if (i % 7 == 6)
                {
                    shake.Start(Dash);
                }

                shake.Tick(0.004f);
            }
        }

        [Test]
        public void IsStillAfterItsTime()
        {
            ShakeMotion shake = Started();
            shake.Tick(Time);
            Assert.That(shake.Offset, Is.EqualTo(Vector2.zero));
            shake.Tick(1f);
            Assert.That(shake.Offset, Is.EqualTo(Vector2.zero));
            Assert.That(new ShakeMotion(Distance, Time, Swings).Offset, Is.EqualTo(Vector2.zero), "before the first kill");
        }

        [Test]
        public void DistanceZero_NeverMoves()
        {
            var shake = new ShakeMotion(0f, Time, Swings);
            shake.Start(Dash);
            Assert.That(shake.Offset, Is.EqualTo(Vector2.zero));
            shake.Tick(0.01f);
            Assert.That(shake.Offset, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void Arena_CameraShakes()
        {
            Scene scene = EditorSceneManager.OpenPreviewScene("Assets/_Game/Scenes/Arena.unity");
            try
            {
                var camera = Single<CameraLetterbox>(scene);
                Assert.That(camera.TryGetComponent(out CameraShake shake), Is.True, $"No {nameof(CameraShake)} on the Main Camera");

                using (var serialized = new SerializedObject(shake))
                {
                    var config = AssetDatabase.LoadAssetAtPath<ShakeConfig>("Assets/_Game/Config/ShakeConfig.asset");
                    Assert.That(config != null, Is.True, "No ShakeConfig.asset");
                    Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(config), "Config");
                    Assert.That(serialized.FindProperty("player").objectReferenceValue, Is.SameAs(Single<PlayerDash>(scene)), "Player");
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static ShakeMotion Started()
        {
            var shake = new ShakeMotion(Distance, Time, Swings);
            shake.Start(Dash);
            return shake;
        }

        private static float Along(ShakeMotion shake) => Vector2.Dot(shake.Offset, Dash);

        private static T Single<T>(Scene scene)
            where T : Component
        {
            T[] found = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
            Assert.That(found.Length, Is.EqualTo(1), $"Number of {typeof(T).Name} in {scene.path}");
            return found[0];
        }
    }
}
