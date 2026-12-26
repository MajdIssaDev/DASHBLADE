using Dashblade.Combat;
using Dashblade.Enemies;
using Dashblade.Flow;
using Dashblade.Waves;
using UnityEngine;

namespace Dashblade.Audio
{
    /// <summary>
    /// Gives every moment of a run its sound (F08d). It only listens: to the player, the run, the endings, and every
    /// enemy and shot the run creates. None of them knows about it, and the game plays the same without it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ArenaSounds : MonoBehaviour
    {
        [SerializeField] private SoundPlayer sounds;

        [SerializeField] private ArenaRun run;

        [SerializeField] private RunEnding ending;

        [SerializeField] private PlayerDash dash;

        [SerializeField] private PlayerHealth health;

        private int hearts;

        private void Awake()
        {
            if (sounds == null || run == null || ending == null || dash == null || health == null)
            {
                Debug.LogError($"{nameof(ArenaSounds)} on '{name}' needs its sounds, run, ending, dash and health assigned.", this);
                enabled = false;
                return;
            }

            dash.DashStarted += OnDashStarted;
            dash.ReadinessChanged += OnReadinessChanged;
            health.HeartsChanged += OnHeartsChanged;
            run.GroupArriving += OnGroupArriving;
            run.WaveCleared += OnWaveCleared;
            run.ChargerCreated += OnChargerCreated;
            run.TurretCreated += OnTurretCreated;
            run.ShotFired += OnShotFired;
            ending.EndingShown += OnEndingShown;
        }

        private void Start()
        {
            hearts = health.Hearts;
        }

        private void OnDestroy()
        {
            if (dash != null)
            {
                dash.DashStarted -= OnDashStarted;
                dash.ReadinessChanged -= OnReadinessChanged;
            }

            if (health != null)
            {
                health.HeartsChanged -= OnHeartsChanged;
            }

            if (run != null)
            {
                run.GroupArriving -= OnGroupArriving;
                run.WaveCleared -= OnWaveCleared;
                run.ChargerCreated -= OnChargerCreated;
                run.TurretCreated -= OnTurretCreated;
                run.ShotFired -= OnShotFired;
            }

            if (ending != null)
            {
                ending.EndingShown -= OnEndingShown;
            }
        }

        private void OnDashStarted()
        {
            sounds.Play(SoundId.Dash);
        }

        private void OnReadinessChanged(bool ready)
        {
            if (ready)
            {
                sounds.Play(SoundId.DashReady);
            }
        }

        private void OnHeartsChanged(int now)
        {
            SoundId? sound = HeartSound.For(hearts, now);
            hearts = now;
            if (sound.HasValue)
            {
                sounds.Play(sound.Value);
            }
        }

        private void OnGroupArriving()
        {
            sounds.Play(SoundId.GroupArrives);
        }

        private void OnWaveCleared()
        {
            sounds.Play(SoundId.WaveCleared);
        }

        private void OnEndingShown(EndingResult result)
        {
            sounds.Play(result == EndingResult.Victory ? SoundId.VictoryJingle : SoundId.DefeatJingle);
        }

        // Enemies and shots, with their events, belong to the same scene as this object, so nothing is unsubscribed.
        private void OnChargerCreated(Charger charger)
        {
            charger.WarningStarted += OnChargerWarning;
            charger.ChargeStarted += OnChargerLaunch;
            charger.WallReached += OnChargerWallStop;
            charger.Target.Killed += OnEnemyDestroyed;
        }

        private void OnTurretCreated(Turret turret)
        {
            turret.WarningStarted += OnTurretCharge;
            turret.Target.Killed += OnEnemyDestroyed;
        }

        private void OnShotFired(Projectile shot)
        {
            sounds.PlayAt(SoundId.TurretShot, X(shot));

            // A dash can hit a shot in the very step that launches it, before anyone hears about the shot.
            if (shot.Target.IsDead)
            {
                OnShotDestroyed(shot.Target);
            }
            else
            {
                shot.Target.Killed += OnShotDestroyed;
            }
        }

        private void OnChargerWarning(Charger charger)
        {
            sounds.PlayAt(SoundId.ChargerWarning, X(charger));
        }

        private void OnChargerLaunch(Charger charger)
        {
            sounds.PlayAt(SoundId.ChargerLaunch, X(charger));
        }

        private void OnChargerWallStop(Charger charger)
        {
            sounds.PlayAt(SoundId.ChargerWallStop, X(charger));
        }

        private void OnTurretCharge(Turret turret)
        {
            sounds.PlayAt(SoundId.TurretCharge, X(turret));
        }

        private void OnEnemyDestroyed(DashTarget enemy)
        {
            sounds.PlayAt(SoundId.EnemyDestroyed, X(enemy));
        }

        private void OnShotDestroyed(DashTarget shot)
        {
            sounds.PlayAt(SoundId.ShotDestroyed, X(shot));
        }

        private static float X(Component thing) => thing.transform.position.x;
    }
}
