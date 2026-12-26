using Dashblade.Enemies;
using NUnit.Framework;
using UnityEditor;

namespace Dashblade.Tests.EditMode
{
    /// <summary>The real ChargerConfig asset holds the spec values (F04, F08b, and the way out of the stuck-Chargers fix).</summary>
    public sealed class ChargerConfigAssetTests
    {
        private const string ConfigPath = "Assets/_Game/Config/ChargerConfig.asset";

        [Test]
        public void Asset_HasTheSpecValues()
        {
            var config = AssetDatabase.LoadAssetAtPath<ChargerConfig>(ConfigPath);
            Assert.That(config != null, Is.True, $"No {nameof(ChargerConfig)} at {ConfigPath}.");
            Assert.That(config.FirstAttackDelay, Is.EqualTo(1f), "First Attack Delay");
            Assert.That(config.WarningTime, Is.EqualTo(1f), "Warning Time");
            Assert.That(config.LockTime, Is.EqualTo(0.4f), "Lock Time");
            Assert.That(config.ChargeSpeed, Is.EqualTo(15f), "Charge Speed");
            Assert.That(config.RestTime, Is.EqualTo(1.5f), "Rest Time");
            Assert.That(config.LaneFadeTime, Is.EqualTo(0.15f), "Lane Fade Time");
            Assert.That(config.WayOutMinLength, Is.EqualTo(1f), "Way Out Min Length");
            Assert.That(System.IO.File.ReadAllText(ConfigPath), Does.Contain("wayOutMinLength: 1"), "Saved in the asset, not only the script default");
        }
    }
}
