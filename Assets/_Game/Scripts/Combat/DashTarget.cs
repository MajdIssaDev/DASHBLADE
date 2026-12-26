using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Marks something the dash can destroy: the F02 dummies, F04's Charger and Turret, and Turret projectiles.
    /// When killed it turns off its collision at once and raises <see cref="Killed"/>. An enemy's sprite then shows the
    /// shared Flash Colour, drawn over its whole shape by the shared Flash Material (F08a), for Flash Time (F09); after
    /// that, with its own material back (at once for a projectile, which never flashes), it fades
    /// from its alive colour to transparent over the shared Fade Time, then the GameObject is removed. The timing
    /// rules live in <see cref="KillFlashTimeline"/>. At the hit an enemy also spawns the shared shockwave ring
    /// (<see cref="KillShockwaveView"/>, rules in <see cref="ShockwaveTimeline"/>); a projectile never does.
    /// Both throw hit sparks (F08b, <see cref="HitSparksView"/>): more and longer ones for an enemy.
    /// A dead target cannot be killed again.
    /// Destroying an enemy is a kill for the dash; destroying a projectile is not (<see cref="CountsAsKill"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DashTarget : MonoBehaviour
    {
        private static readonly List<Collider2D> ColliderBuffer = new List<Collider2D>();

        [SerializeField] private DeathFadeConfig fadeConfig;

        [Tooltip("Sprite that flashes (enemies only) and then fades to transparent when this target is destroyed.")]
        [SerializeField] private SpriteRenderer sprite;

        [Tooltip("On for enemies: destroying this makes the dash ready again at once. Off for projectiles: destroying only those is a miss.")]
        [SerializeField] private bool countsAsKill = true;

        private readonly DeathFadeTimer fade = new DeathFadeTimer();
        private KillFlashTimeline timeline;
        private Color aliveColor;
        private Material aliveMaterial;
        private int killFrame = -1;

        /// <summary>True from the moment this target is destroyed, through its flash and fade.</summary>
        public bool IsDead => fade.IsStarted;

        /// <summary>True if destroying this target counts as a kill for the dash (enemies); false for projectiles.</summary>
        public bool CountsAsKill => countsAsKill;

        /// <summary>Centre of the body, alive or dead.</summary>
        public Vector2 Centre => transform.position;

        /// <summary>
        /// Radius of the body as a circle, in world units, measured at the kill (F12: it slows the hero). 0 while alive.
        /// </summary>
        public float BodyRadius { get; private set; }

        /// <summary>
        /// While false, <see cref="Kill"/> does nothing: the dash passes through without destroying it (for example an
        /// enemy that has not started yet, such as one still fading in). On by default.
        /// </summary>
        public bool IsDestroyable { get; set; } = true;

        /// <summary>Raised once, at the moment this target is destroyed (its collision is already off).</summary>
        public event Action<DashTarget> Killed;

        // Without a config (already logged in Awake) a destroyed target is removed at once: no flash, no fade.
        private float FadeTime => fadeConfig != null ? fadeConfig.FadeTime : 0f;

        private float FlashTime => fadeConfig != null ? fadeConfig.FlashTime : 0f;

        private Color FlashColour => fadeConfig != null ? fadeConfig.FlashColour : Color.white;

        private Material FlashMaterial => fadeConfig != null ? fadeConfig.FlashMaterial : null;

        private void Reset()
        {
            TryGetComponent(out sprite);
        }

        private void Awake()
        {
            if (fadeConfig == null)
            {
                Debug.LogError($"{nameof(DashTarget)} on '{name}' has no {nameof(DeathFadeConfig)} assigned.", this);
            }
            else if (countsAsKill && fadeConfig.FlashMaterial == null)
            {
                Debug.LogError($"The {nameof(DeathFadeConfig)} of {nameof(DashTarget)} on '{name}' has no Flash Material assigned.", this);
            }

            if (fadeConfig != null && fadeConfig.SparksPrefab == null)
            {
                Debug.LogError($"The {nameof(DeathFadeConfig)} of {nameof(DashTarget)} on '{name}' has no Sparks Prefab assigned.", this);
            }

            if (sprite != null)
            {
                aliveColor = sprite.color;
                aliveMaterial = sprite.sharedMaterial;
            }
        }

        /// <summary>
        /// Destroys this target. Returns true if it was alive and destroyable (it is destroyed now), false if it was
        /// already dead or is not destroyable. Whether that is a kill for the dash is <see cref="CountsAsKill"/>.
        /// </summary>
        public bool Kill()
        {
            if (!IsDestroyable || !fade.TryStart())
            {
                return false;
            }

            killFrame = Time.frameCount;
            timeline = KillFlashTimeline.ForTarget(countsAsKill, FlashTime, FadeTime);

            GetComponents(ColliderBuffer);
            foreach (Collider2D hitbox in ColliderBuffer)
            {
                // Before it goes: a collider that is off has no size.
                Vector2 halfSize = hitbox.bounds.extents;
                BodyRadius = Mathf.Max(BodyRadius, Mathf.Min(halfSize.x, halfSize.y));
                hitbox.enabled = false;
            }

            ColliderBuffer.Clear();

            SpawnShockwave();
            SpawnSparks();
            Killed?.Invoke(this);
            ApplyFade();
            return true;
        }

        private void Update()
        {
            // This frame's time passed before the kill, so the flash and fade start counting on the next frame.
            if (!fade.IsStarted || Time.frameCount == killFrame)
            {
                return;
            }

            fade.Tick(Time.deltaTime);
            ApplyFade();
        }

        /// <summary>
        /// Enemies only: spawns the config's shockwave ring at this position when <see cref="ShockwaveTimeline.ForTarget"/>
        /// gives a ring (Counts As Kill on and Shockwave Time above 0), unless there is no config or prefab. The ring
        /// lives on its own, independent of this target.
        /// </summary>
        private void SpawnShockwave()
        {
            if (fadeConfig == null || fadeConfig.ShockwavePrefab == null)
            {
                return;
            }

            ShockwaveTimeline shockwave = ShockwaveTimeline.ForTarget(
                countsAsKill, fadeConfig.ShockwaveTime, fadeConfig.ShockwaveStartWidth, fadeConfig.ShockwaveEndWidth);
            if (!shockwave.HasRing)
            {
                return;
            }

            KillShockwaveView ring = Instantiate(fadeConfig.ShockwavePrefab, transform.position, Quaternion.identity);
            ring.Play(shockwave, fadeConfig.ShockwaveColour);
        }

        /// <summary>
        /// Spawns the config's hit sparks at this position, unless there is no config or prefab. They live on their own,
        /// like the ring; their first direction is random.
        /// </summary>
        private void SpawnSparks()
        {
            if (fadeConfig == null || fadeConfig.SparksPrefab == null)
            {
                return;
            }

            SparkBurst burst = SparkBurst.ForTarget(
                countsAsKill, fadeConfig.EnemySparkCount, fadeConfig.ShotSparkCount,
                fadeConfig.SparkTime, fadeConfig.SparkDistance, UnityEngine.Random.Range(0f, 360f));
            HitSparksView sparks = Instantiate(fadeConfig.SparksPrefab, transform.position, Quaternion.identity);
            sparks.Play(burst, countsAsKill ? fadeConfig.EnemySparkLength : fadeConfig.ShotSparkLength);
        }

        /// <summary>Shows the flash or fade colour for the time since the kill, and removes the target when done.</summary>
        private void ApplyFade()
        {
            float elapsed = fade.Elapsed;
            if (sprite != null)
            {
                sprite.color = timeline.SpriteColour(elapsed, aliveColor, FlashColour);
                sprite.sharedMaterial = timeline.IsFlashing(elapsed) && FlashMaterial != null ? FlashMaterial : aliveMaterial;
            }

            if (timeline.IsFinished(elapsed))
            {
                Destroy(gameObject);
            }
        }
    }
}
