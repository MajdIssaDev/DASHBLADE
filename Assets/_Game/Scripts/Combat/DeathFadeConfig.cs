using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Tuning numbers for how a destroyed enemy disappears (F02 fade, F09 hit flash and shockwave ring). The asset lives at
    /// Assets/_Game/Config/DeathFadeConfig.asset and is shared by every <see cref="DashTarget"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "DeathFadeConfig", menuName = "Dashblade/Death Fade Config")]
    public sealed class DeathFadeConfig : ScriptableObject
    {
        [Tooltip("Seconds a destroyed enemy takes to fade to transparent before it is removed.")]
        [Min(0f)]
        [SerializeField] private float fadeTime = 0.3f;

        [Tooltip("Seconds a destroyed enemy shows the Flash Colour from the hit, before its fade starts (F09). 0 = no flash. Projectiles never flash.")]
        [Min(0f)]
        [SerializeField] private float flashTime = 0.2f;

        [Tooltip("Colour a destroyed enemy's sprite turns during the flash (F09).")]
        [SerializeField] private Color flashColour = Color.white;

        [Tooltip("Material a destroyed enemy's sprite uses during the flash (F08a): Assets/_Game/Art/Shaders/SpriteFlash.mat. It fills the whole sprite with the Flash Colour; a tint alone cannot turn a coloured sprite white.")]
        [SerializeField] private Material flashMaterial;

        [Tooltip("Seconds a destroyed enemy's shockwave ring takes to grow from Start Width to End Width and fade out, from the hit (F09). 0 = no ring. Projectiles never get a ring.")]
        [Min(0f)]
        [SerializeField] private float shockwaveTime = 0.25f;

        [Tooltip("Outer width of the shockwave ring at the hit, in units (F09).")]
        [Min(0f)]
        [SerializeField] private float shockwaveStartWidth = 1f;

        [Tooltip("Outer width of the shockwave ring when Shockwave Time ends, in units (F09).")]
        [Min(0f)]
        [SerializeField] private float shockwaveEndWidth = 3f;

        [Tooltip("Colour of the shockwave ring at the hit; its alpha fades to transparent over Shockwave Time (F09).")]
        [SerializeField] private Color shockwaveColour = Color.white;

        [Tooltip("Ring prefab a destroyed enemy spawns at its position (F09): Assets/_Game/Prefabs/KillShockwave.prefab. Empty = no ring.")]
        [SerializeField] private KillShockwaveView shockwavePrefab;

        public float FadeTime => fadeTime;

        /// <summary>Seconds a destroyed enemy flashes before its fade starts (F09).</summary>
        public float FlashTime => flashTime;

        /// <summary>Sprite colour during the flash (F09).</summary>
        public Color FlashColour => flashColour;

        /// <summary>Material a destroyed enemy's sprite uses during the flash (F08a).</summary>
        public Material FlashMaterial => flashMaterial;

        /// <summary>Seconds a kill's shockwave ring grows and fades out (F09).</summary>
        public float ShockwaveTime => shockwaveTime;

        /// <summary>Outer width of the ring at the hit, in units (F09).</summary>
        public float ShockwaveStartWidth => shockwaveStartWidth;

        /// <summary>Outer width of the ring at the end of Shockwave Time, in units (F09).</summary>
        public float ShockwaveEndWidth => shockwaveEndWidth;

        /// <summary>Colour of the ring at the hit; its alpha fades to 0 (F09).</summary>
        public Color ShockwaveColour => shockwaveColour;

        /// <summary>The ring a killed enemy spawns at its position (F09).</summary>
        public KillShockwaveView ShockwavePrefab => shockwavePrefab;
    }
}
