using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dashblade.UI
{
    /// <summary>What a button looks like at a moment.</summary>
    public enum ButtonState
    {
        Normal,
        Hover,
        Pressed,
        Disabled,
    }

    /// <summary>
    /// Gives a button the shared look of its <see cref="ButtonStyle"/> (F08c): block, text colour and text position for
    /// normal, hover, pressed and disabled. Unity's own button can swap the image but not the text. This component only
    /// changes the look; clicks stay with the <see cref="Button"/>, whose own transition is None.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class ButtonLook : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("The look all buttons share.")]
        [SerializeField] private ButtonStyle style;

        [SerializeField] private Button button;

        [Tooltip("The button's own image. It is also the area that takes clicks, so it never moves.")]
        [SerializeField] private Image block;

        [SerializeField] private Text label;

        private Vector2 labelRest;
        private bool cursorOn;
        private bool held;

        /// <summary>The state for a cursor that is on the button or not, with the mouse button held on it or not.</summary>
        public static ButtonState StateFor(bool usable, bool cursorOn, bool held)
        {
            if (!usable)
            {
                return ButtonState.Disabled;
            }

            if (!cursorOn)
            {
                return ButtonState.Normal;
            }

            return held ? ButtonState.Pressed : ButtonState.Hover;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            cursorOn = true;
            Show();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            cursorOn = false;
            Show();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Only the left button clicks, so only it presses.
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                held = true;
                Show();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                held = false;
                Show();
            }
        }

        private void Awake()
        {
            var missing = new List<string>();
            if (style == null) missing.Add(nameof(style));
            if (button == null) missing.Add(nameof(button));
            if (block == null) missing.Add(nameof(block));
            if (label == null) missing.Add(nameof(label));
            if (missing.Count > 0)
            {
                Debug.LogError($"{nameof(ButtonLook)} on '{name}' needs its {string.Join(", ", missing)} assigned.", this);
                enabled = false;
                return;
            }

            foreach (string image in style.MissingImages())
            {
                Debug.LogError($"{nameof(ButtonStyle)} '{style.name}' has no image for '{image}'.", style);
            }

            labelRest = label.rectTransform.anchoredPosition;
        }

        private void OnEnable()
        {
            Show();
        }

        private void OnDisable()
        {
            // A panel can close under the cursor. The button must not come back lit or pressed.
            cursorOn = false;
            held = false;
        }

        private void Show()
        {
            ButtonState state = StateFor(button.interactable, cursorOn, held);
            block.sprite = style.BlockFor(state);
            label.color = style.TextFor(state);
            label.rectTransform.anchoredPosition =
                state == ButtonState.Pressed ? labelRest + Vector2.down * style.PressedDepth : labelRest;
        }
    }
}
