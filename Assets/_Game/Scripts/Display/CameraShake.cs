using Dashblade.Combat;
using UnityEngine;

namespace Dashblade.Display
{
    /// <summary>
    /// Thin scene wrapper: shakes this camera when the dash kills an enemy (F12). The movement lives in
    /// <see cref="ShakeMotion"/>. It only listens to <see cref="PlayerDash"/>; the game plays the same without it.
    /// </summary>
    /// <remarks>
    /// The camera is away from its normal place only while the picture is drawn: LateUpdate moves it, and this Update puts
    /// it back before the game's other scripts run, so aiming always uses the normal place. The HUD hangs on the camera
    /// and moves with it, so it stays still on the screen.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(-110)]
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField] private ShakeConfig config;

        [Tooltip("The player whose kills shake the picture.")]
        [SerializeField] private PlayerDash player;

        private ShakeMotion motion;
        private Vector3 normalPlace;

        private void Awake()
        {
            normalPlace = transform.localPosition;
            if (config == null || player == null)
            {
                Debug.LogError($"{nameof(CameraShake)} on '{name}' needs its config and player assigned.", this);
                enabled = false;
                return;
            }

            motion = NewMotion();
        }

        private void OnEnable()
        {
            player.EnemyKilled += OnEnemyKilled;
        }

        private void OnDisable()
        {
            if (player != null)
            {
                player.EnemyKilled -= OnEnemyKilled;
            }

            transform.localPosition = normalPlace;
        }

        private void Update()
        {
            transform.localPosition = normalPlace;
            motion.Tick(Time.deltaTime);
        }

        private void LateUpdate()
        {
            transform.localPosition = normalPlace + (Vector3)motion.CameraOffset;
        }

        private void OnEnemyKilled(DashTarget enemy)
        {
            // Made anew, so values changed in the config while playing count from the next kill on.
            motion = NewMotion();
            motion.Start(player.DashDirection);
        }

        private ShakeMotion NewMotion() => new ShakeMotion(config.ShakeDistance, config.ShakeTime, config.ShakeSwings);
    }
}
