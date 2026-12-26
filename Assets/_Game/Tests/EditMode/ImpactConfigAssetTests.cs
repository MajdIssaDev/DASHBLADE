using Dashblade.Combat;
using Dashblade.Display;
using Dashblade.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>The config assets hold the F12 values (criterion 12).</summary>
    public sealed class ImpactConfigAssetTests
    {
        private const string ConfigFolder = "Assets/_Game/Config/";

        [Test]
        public void DashConfig_SpeedOverBody_IsAThird()
        {
            Assert.That(Load<DashConfig>().SpeedOverBody, Is.EqualTo(0.333f));
        }

        [Test]
        public void DashConfig_EarlyClickTime_IsATenth()
        {
            Assert.That(Load<DashConfig>().EarlyClickTime, Is.EqualTo(0.1f));
        }

        [Test]
        public void PlayerConfig_SpeedOverBody_IsTwoThirds()
        {
            Assert.That(Load<PlayerConfig>().SpeedOverBody, Is.EqualTo(0.667f));
        }

        [Test]
        public void ShakeConfig_HasTheSpecValues()
        {
            var config = Load<ShakeConfig>();
            Assert.That(config.ShakeDistance, Is.EqualTo(0.2f));
            Assert.That(config.ShakeTime, Is.EqualTo(0.15f));
            Assert.That(config.ShakeSwings, Is.EqualTo(2f));
        }

        private static T Load<T>()
            where T : ScriptableObject
        {
            string path = ConfigFolder + typeof(T).Name + ".asset";
            var config = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.That(config != null, Is.True, $"No {path}.");
            return config;
        }
    }
}
