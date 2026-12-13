using Dashblade.Combat;
using Dashblade.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F09: the kill shockwave prefab is a thin ring outline that looks like the Turret warning ring and hits nothing.</summary>
    public sealed class KillShockwavePrefabTests
    {
        private const string ShockwavePath = "Assets/_Game/Prefabs/KillShockwave.prefab";
        private const string TurretPath = "Assets/_Game/Prefabs/Turret.prefab";

        private static GameObject LoadPrefab(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(prefab, Is.Not.Null, $"No prefab at {path}.");
            return prefab;
        }

        [Test]
        public void Prefab_HasRingLikeTheTurretWarning()
        {
            GameObject shockwave = LoadPrefab(ShockwavePath);
            Assert.That(shockwave.TryGetComponent(out LineRenderer line), Is.True, "No LineRenderer on the shockwave prefab.");

            TurretRingView turretRing = LoadPrefab(TurretPath).GetComponentInChildren<TurretRingView>(true);
            Assert.That(turretRing, Is.Not.Null, "No TurretRingView on the Turret prefab.");
            Assert.That(turretRing.TryGetComponent(out LineRenderer turretLine), Is.True, "No LineRenderer on the Turret ring.");

            Assert.That(line.widthMultiplier, Is.EqualTo(0.1f).Within(0.0001f));
            Assert.That(line.sortingOrder, Is.EqualTo(-1));
            Assert.That(line.sharedMaterial, Is.Not.Null);
            Assert.That(line.sharedMaterial, Is.SameAs(turretLine.sharedMaterial));
            Assert.That(shockwave.GetComponentsInChildren<Collider2D>(true), Is.Empty, "The ring must only be a picture.");
        }
    }
}
