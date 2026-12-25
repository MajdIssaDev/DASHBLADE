using UnityEngine;

namespace Dashblade.Enemies
{
    /// <summary>
    /// The Charger's warning: a see-through strip of arrows as wide as the Charger from its centre to the wall it
    /// will hit, and a solid bar that grows along the strip from the Charger. Both repeat a 1 × 1 unit image (Tiled
    /// draw mode) and are resized and turned each frame, so the arrows are never stretched (F08b). Their material
    /// (Lane Fade) fades them at both ends of the lane, and <see cref="WarningFade"/> lets the whole warning appear and
    /// disappear softly: after <see cref="Hide"/> it fades out where it was. Draw order (set on the renderers) keeps
    /// them above the floor and the dash effects, and under the enemies and the player. Shows only what it is told; the
    /// Charger decides. If something is not assigned it shows the rest: a Charger must never charge without a warning.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ChargerLaneView : MonoBehaviour
    {
        private static readonly int FadeStartId = Shader.PropertyToID("_FadeStart");
        private static readonly int LaneLengthId = Shader.PropertyToID("_LaneLength");
        private static readonly int SpriteLengthId = Shader.PropertyToID("_SpriteLength");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");

        [Tooltip("Holds the Lane Fade Time.")]
        [SerializeField] private ChargerConfig config;

        [Tooltip("The see-through strip of arrows along the whole lane. Its Draw Mode must be Tiled.")]
        [SerializeField] private SpriteRenderer strip;

        [Tooltip("The solid bar that grows along the strip during the warning. Its Draw Mode must be Tiled.")]
        [SerializeField] private SpriteRenderer bar;

        private readonly WarningFade fade = new WarningFade();
        private MaterialPropertyBlock properties;
        private bool shown;
        private Vector2 origin;
        private Vector2 direction;
        private float length;
        private float width;
        private float fill;

        // Without a config (already logged in Awake) the lane appears and disappears at once.
        private float FadeTime => config != null ? config.LaneFadeTime : 0f;

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogError($"{nameof(ChargerLaneView)} on '{name}' has no Config assigned; the lane shows without its fade.", this);
            }

            Check(strip, "Strip");
            Check(bar, "Bar");
            TurnOff();
        }

        private void Update()
        {
            // The Charger runs first, so this frame's lane is already known.
            fade.Step(shown, Time.deltaTime, FadeTime);
            if (shown || fade.Opacity > 0f)
            {
                Draw();
            }
            else
            {
                TurnOff();
            }
        }

        /// <summary>Shows the lane.</summary>
        /// <param name="origin">The Charger's centre, where the strip and the bar start.</param>
        /// <param name="direction">Unit vector along the lane.</param>
        /// <param name="length">Distance from the Charger's centre to the wall.</param>
        /// <param name="width">Strip width (the Charger's width).</param>
        /// <param name="fill">How far the bar has grown, 0..1 (1 = at the wall).</param>
        public void Show(Vector2 origin, Vector2 direction, float length, float width, float fill)
        {
            shown = true;
            this.origin = origin;
            this.direction = direction;
            this.length = Mathf.Max(0f, length);
            this.width = width;
            this.fill = Mathf.Clamp01(fill);
            Draw();
        }

        /// <summary>Ends the warning: the lane stays where it was and fades out.</summary>
        public void Hide()
        {
            shown = false;
        }

        private void Check(SpriteRenderer part, string field)
        {
            if (part == null)
            {
                Debug.LogError($"{nameof(ChargerLaneView)} on '{name}' has no {field} assigned.", this);
            }
            else if (part.sprite == null)
            {
                Debug.LogError($"The {field} of {nameof(ChargerLaneView)} on '{name}' has no sprite.", this);
            }
        }

        private void Draw()
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            Place(strip, rotation, length);
            Place(bar, rotation, length * fill);
        }

        private void TurnOff()
        {
            if (strip != null)
            {
                strip.enabled = false;
            }

            if (bar != null)
            {
                bar.enabled = false;
            }
        }

        private void Place(SpriteRenderer sprite, Quaternion rotation, float spriteLength)
        {
            if (sprite == null)
            {
                return;
            }

            Transform t = sprite.transform;
            Vector2 middle = origin + direction * (spriteLength * 0.5f);
            t.SetPositionAndRotation(new Vector3(middle.x, middle.y, t.position.z), rotation);

            // Its parents are never scaled, so the tiled size is its size in the world.
            sprite.size = new Vector2(spriteLength, width);

            properties ??= new MaterialPropertyBlock();
            sprite.GetPropertyBlock(properties);
            properties.SetFloat(SpriteLengthId, spriteLength);
            properties.SetFloat(LaneLengthId, length);

            // The lane is as wide as the Charger, so half its width is the distance to the Charger's edge.
            properties.SetFloat(FadeStartId, width * 0.5f);
            properties.SetFloat(OpacityId, fade.Opacity);
            sprite.SetPropertyBlock(properties);
            sprite.enabled = spriteLength > 0f;
        }
    }
}
