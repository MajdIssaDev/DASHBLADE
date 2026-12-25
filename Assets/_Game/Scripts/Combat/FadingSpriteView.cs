using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// A picture that fades out where it is and then removes itself: an afterimage or the slash arc (F08b). It runs on
    /// game time, so the pause freezes it, and it has no collider.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class FadingSpriteView : MonoBehaviour
    {
        private readonly DeathFadeTimer fade = new DeathFadeTimer();
        private SpriteRenderer sprite;
        private Color colour;
        private float fadeTime;
        private int playFrame = -1;

        /// <summary>Shows the sprite in <paramref name="colour"/> and fades it out over <paramref name="fadeTime"/> seconds.</summary>
        public void Play(Color colour, float fadeTime)
        {
            sprite = GetComponent<SpriteRenderer>();
            if (sprite.sprite == null)
            {
                Debug.LogError($"The {nameof(SpriteRenderer)} of {nameof(FadingSpriteView)} on '{name}' has no sprite.", this);
            }

            this.colour = colour;
            this.fadeTime = fadeTime;
            playFrame = Time.frameCount;
            fade.TryStart();
            Apply();
        }

        private void Update()
        {
            // This frame's time passed before the picture appeared, so its fade starts counting on the next frame.
            if (!fade.IsStarted || Time.frameCount == playFrame)
            {
                return;
            }

            fade.Tick(Time.deltaTime);
            Apply();
        }

        private void Apply()
        {
            Color shown = colour;
            shown.a *= fade.Alpha(fadeTime);
            sprite.color = shown;

            if (fade.IsFinished(fadeTime))
            {
                Destroy(gameObject);
            }
        }
    }
}
