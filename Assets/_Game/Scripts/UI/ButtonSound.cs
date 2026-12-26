using Dashblade.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dashblade.UI
{
    /// <summary>
    /// The sounds of a button (F08d): one when the cursor comes onto it, one when it is clicked. A button that cannot be
    /// used is silent. The click is heard to its end even when it loads another scene.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class ButtonSound : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private Button button;

        [SerializeField] private SoundPlayer sounds;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button.interactable)
            {
                sounds.Play(SoundId.ButtonHover);
            }
        }

        private void Awake()
        {
            if (button == null || sounds == null)
            {
                Debug.LogError($"{nameof(ButtonSound)} on '{name}' needs its button and sounds assigned.", this);
                enabled = false;
                return;
            }

            button.onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            sounds.PlayPastTheScene(SoundId.ButtonClick);
        }
    }
}
