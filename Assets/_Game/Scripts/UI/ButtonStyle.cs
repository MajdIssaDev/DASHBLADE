using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.UI
{
    /// <summary>
    /// The one look that every button in the game shares (F08c): an image and a text colour for each state, and how far
    /// the text sinks when the button is pressed. <see cref="ButtonLook"/> applies it. The colours are the ones in
    /// <c>Docs/ArtStyle.md</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "ButtonStyle", menuName = "Dashblade/Button Style")]
    public sealed class ButtonStyle : ScriptableObject
    {
        [Tooltip("The block while the cursor is somewhere else.")]
        [SerializeField] private Sprite normal;

        [Tooltip("The block while the cursor is on it.")]
        [SerializeField] private Sprite hover;

        [Tooltip("The block while the mouse button is held on it. Its picture already sits lower by Pressed Depth.")]
        [SerializeField] private Sprite pressed;

        [Tooltip("The block of a button that cannot be used.")]
        [SerializeField] private Sprite disabled;

        [Tooltip("Text on the normal block.")]
        [SerializeField] private Color normalText = UiPalette.Ivory;

        [Tooltip("Text on the hover and pressed blocks.")]
        [SerializeField] private Color activeText = UiPalette.Ink;

        [Tooltip("Text on the disabled block.")]
        [SerializeField] private Color disabledText = UiPalette.Stone;

        [Tooltip("How much lower the text sits while the button is pressed, in pixels of the 1920 x 1080 layout.")]
        [SerializeField, Min(0f)] private float pressedDepth = 4f;

        public float PressedDepth => pressedDepth;

        public Sprite BlockFor(ButtonState state)
        {
            switch (state)
            {
                case ButtonState.Hover:
                    return hover;
                case ButtonState.Pressed:
                    return pressed;
                case ButtonState.Disabled:
                    return disabled;
                default:
                    return normal;
            }
        }

        public Color TextFor(ButtonState state)
        {
            switch (state)
            {
                case ButtonState.Hover:
                case ButtonState.Pressed:
                    return activeText;
                case ButtonState.Disabled:
                    return disabledText;
                default:
                    return normalText;
            }
        }

        /// <summary>The names of the image fields that are empty.</summary>
        public IEnumerable<string> MissingImages()
        {
            if (normal == null)
            {
                yield return nameof(normal);
            }

            if (hover == null)
            {
                yield return nameof(hover);
            }

            if (pressed == null)
            {
                yield return nameof(pressed);
            }

            if (disabled == null)
            {
                yield return nameof(disabled);
            }
        }
    }
}
