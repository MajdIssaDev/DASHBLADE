using Dashblade.Flow;
using Dashblade.Waves;
using UnityEngine;

namespace Dashblade.Audio
{
    /// <summary>
    /// The combat track of one run (F08d): starts with the arena, repeats, gets quieter while paused and fades out when
    /// the run ends. The levels come from <see cref="MusicLevel"/>. Loading the arena again starts it from its beginning.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatMusic : MonoBehaviour
    {
        [SerializeField] private MusicConfig config;

        [Tooltip("The run whose victory or defeat ends the music.")]
        [SerializeField] private ArenaRun run;

        [Tooltip("The pause that makes the music quieter.")]
        [SerializeField] private RunPause pause;

        private MusicLevel level;
        private AudioSource source;

        private void Awake()
        {
            if (config == null || run == null || pause == null)
            {
                Debug.LogError($"{nameof(CombatMusic)} on '{name}' needs its {nameof(MusicConfig)}, run and pause assigned.", this);
                enabled = false;
                return;
            }

            if (config.Track == null)
            {
                Debug.LogError($"{nameof(MusicConfig)} '{config.name}' has no track.", config);
                enabled = false;
                return;
            }

            level = new MusicLevel(config.PausedLevel, config.ChangeTime, config.FadeOutTime);
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = true;
            source.clip = config.Track;
            source.volume = config.Volume;

            run.VictoryReached += OnRunOver;
            run.DefeatReached += OnRunOver;
            pause.StateChanged += OnPauseChanged;
        }

        private void Start()
        {
            source.Play();
        }

        private void OnDestroy()
        {
            if (run != null)
            {
                run.VictoryReached -= OnRunOver;
                run.DefeatReached -= OnRunOver;
            }

            if (pause != null)
            {
                pause.StateChanged -= OnPauseChanged;
            }
        }

        private void Update()
        {
            level.Tick(Time.unscaledDeltaTime);

            // Read each frame, so a volume changed in the config while playing is heard at once.
            source.volume = config.Volume * level.Level;
            if (level.IsOver && source.isPlaying)
            {
                source.Stop();
            }
        }

        private void OnRunOver()
        {
            level.EndRun();
        }

        private void OnPauseChanged(PauseState state)
        {
            level.SetPaused(state != PauseState.Playing);
        }
    }
}
