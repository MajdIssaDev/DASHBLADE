using Dashblade.Combat;
using UnityEngine;

namespace Dashblade.Display
{
    /// <summary>
    /// Shows dash readiness on the hero: tints the white gem on the mask's forehead cyan while the dash is ready and
    /// stone grey while it is not. It only listens to <see cref="PlayerDash.ReadinessChanged"/>; the dash knows
    /// nothing about it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DashReadyIndicator : MonoBehaviour
    {
        [SerializeField] private PlayerDash dash;
        [SerializeField] private SpriteRenderer target;

        // Cyan #2DE2E6 and stone #5A6480 from Docs/ArtStyle.md.
        [SerializeField] private Color readyColor = new Color32(0x2D, 0xE2, 0xE6, 0xFF);
        [SerializeField] private Color notReadyColor = new Color32(0x5A, 0x64, 0x80, 0xFF);

        private void OnEnable()
        {
            if (dash == null || target == null)
            {
                Debug.LogError($"{nameof(DashReadyIndicator)} on '{name}' needs a {nameof(PlayerDash)} and a target {nameof(SpriteRenderer)}.", this);
                enabled = false;
                return;
            }

            dash.ReadinessChanged += Show;
            Show(dash.IsReady);
        }

        private void OnDisable()
        {
            if (dash != null)
            {
                dash.ReadinessChanged -= Show;
            }
        }

        private void Show(bool isReady)
        {
            target.color = isReady ? readyColor : notReadyColor;
        }
    }
}
