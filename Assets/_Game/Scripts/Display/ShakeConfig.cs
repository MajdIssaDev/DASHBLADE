using UnityEngine;

namespace Dashblade.Display
{
    /// <summary>
    /// Tuning numbers for the screen shake at a kill (F12). The asset lives at Assets/_Game/Config/ShakeConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "ShakeConfig", menuName = "Dashblade/Shake Config")]
    public sealed class ShakeConfig : ScriptableObject
    {
        [Tooltip("How far the picture moves at most, in world units, along the dash. 0 = no shake.")]
        [Min(0f)]
        [SerializeField] private float shakeDistance = 0.2f;

        [Tooltip("Seconds from the kill until the picture is still again.")]
        [Min(0f)]
        [SerializeField] private float shakeTime = 0.15f;

        [Tooltip("How many times the picture swings back and forth in the Shake Time.")]
        [Min(0f)]
        [SerializeField] private float shakeSwings = 2f;

        public float ShakeDistance => shakeDistance;
        public float ShakeTime => shakeTime;
        public float ShakeSwings => shakeSwings;
    }
}
