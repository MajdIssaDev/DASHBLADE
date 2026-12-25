using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Shows what a dash looks like (F08b): cyan copies of the hero along the path (<see cref="AfterimageTrail"/>) and
    /// one slash arc at the first hit. It only listens to <see cref="PlayerDash"/>; the dash plays the same without it.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerDash))]
    public sealed class DashEffectsView : MonoBehaviour
    {
        [SerializeField] private DashEffectsConfig config;

        private PlayerDash dash;
        private Vector2 start;
        private int shownCount;
        private bool following;
        private bool slashShown;

        private void Awake()
        {
            dash = GetComponent<PlayerDash>();
            if (config == null)
            {
                Debug.LogError($"{nameof(DashEffectsView)} on '{name}' has no {nameof(DashEffectsConfig)} assigned.", this);
                enabled = false;
                return;
            }

            Check(config.AfterimagePrefab, "Afterimage Prefab");
            Check(config.SlashPrefab, "Slash Prefab");
        }

        private void OnEnable()
        {
            dash.DashStarted += OnDashStarted;
            dash.TargetStruck += OnTargetStruck;
        }

        private void OnDisable()
        {
            dash.DashStarted -= OnDashStarted;
            dash.TargetStruck -= OnTargetStruck;
        }

        private void LateUpdate()
        {
            if (!following)
            {
                return;
            }

            // After the dash has moved the hero this frame. A long frame can owe several afterimages at once.
            Vector2 path = dash.HitCentre - start;
            float travelled = path.magnitude;
            int due = AfterimageTrail.DueCount(travelled, config.AfterimageSpacing);
            for (; shownCount < due; shownCount++)
            {
                Vector2 point = start + path / travelled * (shownCount * config.AfterimageSpacing);
                Spawn(config.AfterimagePrefab, point, config.AfterimageColour, config.AfterimageTime);
            }

            // The frame the dash ends is still followed above, so its last stretch is never missed.
            following = dash.IsDashing;
        }

        private void OnDashStarted()
        {
            start = dash.HitCentre;
            shownCount = 0;
            following = true;
            slashShown = false;
        }

        private void OnTargetStruck()
        {
            if (slashShown)
            {
                return;
            }

            slashShown = true;
            Spawn(config.SlashPrefab, dash.HitCentre, Color.white, config.SlashTime);
        }

        private void Check(FadingSpriteView prefab, string field)
        {
            if (prefab == null)
            {
                Debug.LogError($"The {nameof(DashEffectsConfig)} of {nameof(DashEffectsView)} on '{name}' has no {field} assigned.", this);
            }
        }

        /// <summary>
        /// Leaves a picture behind, turned the way the hero faces (the dash locks the facing). A missing prefab (already
        /// logged in Awake) only leaves out its own picture.
        /// </summary>
        private void Spawn(FadingSpriteView prefab, Vector2 point, Color colour, float fadeTime)
        {
            if (prefab == null)
            {
                return;
            }

            Instantiate(prefab, new Vector3(point.x, point.y, transform.position.z), transform.rotation).Play(colour, fadeTime);
        }
    }
}
