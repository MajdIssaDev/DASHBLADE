using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Dashblade.Audio
{
    /// <summary>
    /// Plays the game's sound effects (F08d), one per scene. What is asked for during a frame is played at its end, so
    /// identical sounds of one frame can share the volume of one (<see cref="SoundRules"/>). A missing clip is named
    /// once and stays silent.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(1000)]
    public sealed class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private SoundConfig config;

        private readonly List<Request> requests = new List<Request>();
        private AudioSource[] voices = System.Array.Empty<AudioSource>();
        private bool[] busy;
        private int[] startOrder;
        private int started;

        /// <summary>Plays a sound in the centre.</summary>
        public void Play(SoundId sound)
        {
            PlayAt(sound, 0f);
        }

        /// <summary>Plays a sound on the side where it happens: x is its place in the arena.</summary>
        public void PlayAt(SoundId sound, float x)
        {
            // Without a config (already logged in Awake) nothing would ever empty the list.
            if (config != null)
            {
                requests.Add(new Request(sound, x));
            }
        }

        /// <summary>
        /// Plays a sound that is heard to its end even if this scene is left at once: a click on Play, Retry or Menu.
        /// </summary>
        public void PlayPastTheScene(SoundId sound)
        {
            SoundConfig.Entry entry = config != null ? config.Find(sound) : null;
            if (entry == null)
            {
                return;
            }

            var carrier = new GameObject($"{sound} (sound)");
            DontDestroyOnLoad(carrier);
            AudioSource source = AddSource(carrier);
            source.clip = entry.Clip;
            source.volume = entry.Volume;
            source.pitch = SoundRules.PitchFor(Random.value, entry.VariesPitch, config.PitchVariation);
            source.Play();

            // Counted in game time: after a click on the pause panel it is removed a moment after the game goes on.
            Destroy(carrier, entry.Clip.length / source.pitch);
        }

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogError($"{nameof(SoundPlayer)} on '{name}' has no {nameof(SoundConfig)} assigned.", this);
                enabled = false;
                return;
            }

            foreach (SoundId missing in config.MissingSounds())
            {
                Debug.LogError($"{nameof(SoundConfig)} '{config.name}' has no clip for {missing}.", config);
            }

            voices = new AudioSource[config.Voices];
            busy = new bool[config.Voices];
            startOrder = new int[config.Voices];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = AddSource(gameObject);
            }
        }

        private void LateUpdate()
        {
            foreach (Request request in requests)
            {
                SoundConfig.Entry entry = config.Find(request.Sound);
                if (entry != null)
                {
                    Begin(entry, request.X, Together(request.Sound));
                }
            }

            requests.Clear();
        }

        private void Begin(SoundConfig.Entry entry, float x, int together)
        {
            for (int i = 0; i < voices.Length; i++)
            {
                busy[i] = voices[i].isPlaying;
            }

            int voice = SoundRules.PickVoice(busy, startOrder);
            startOrder[voice] = ++started;

            AudioSource source = voices[voice];
            source.Stop();
            source.clip = entry.Clip;
            source.volume = SoundRules.VolumeFor(entry.Volume, together);
            source.pitch = SoundRules.PitchFor(Random.value, entry.VariesPitch, config.PitchVariation);
            source.panStereo = SoundRules.PanFor(x, config.ArenaHalfWidth, config.SideAmount);
            source.Play();
        }

        private int Together(SoundId sound)
        {
            int count = 0;
            foreach (Request request in requests)
            {
                if (request.Sound == sound)
                {
                    count++;
                }
            }

            return count;
        }

        private static AudioSource AddSource(GameObject owner)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private readonly struct Request
        {
            public Request(SoundId sound, float x)
            {
                Sound = sound;
                X = x;
            }

            public SoundId Sound { get; }

            public float X { get; }
        }
    }
}
