using UnityEngine;

namespace Dashblade.Enemies
{
    /// <summary>
    /// How visible a warning is (F08b): it rises to full while the warning is shown and falls back to nothing after it
    /// ends, so the warning never pops on or off. It only changes the picture, never when the attack happens.
    /// </summary>
    public sealed class WarningFade
    {
        /// <summary>0 = invisible, 1 = fully shown.</summary>
        public float Opacity { get; private set; }

        /// <summary>Moves the opacity towards shown or hidden; the whole way takes <paramref name="fadeTime"/> seconds.</summary>
        public void Step(bool shown, float deltaTime, float fadeTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            float target = shown ? 1f : 0f;
            Opacity = fadeTime <= 0f ? target : Mathf.MoveTowards(Opacity, target, deltaTime / fadeTime);
        }
    }
}
