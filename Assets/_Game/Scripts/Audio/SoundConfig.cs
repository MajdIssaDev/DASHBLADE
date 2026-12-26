using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.Audio
{
    /// <summary>
    /// Every sound effect and jingle with its volume, and how sounds vary (F08d). The asset lives at
    /// Assets/_Game/Config/SoundConfig.asset. All files are equally loud, so the volumes decide what stands out.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundConfig", menuName = "Dashblade/Sound Config")]
    public sealed class SoundConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private SoundId sound;

            [SerializeField] private AudioClip clip;

            [Tooltip("Warnings and hurt 1, dash, destroyed enemies and jingles 0.7, the rest 0.5, buttons 0.35.")]
            [Range(0f, 1f)]
            [SerializeField] private float volume = 0.5f;

            [Tooltip("On for actions, which sound a little different each time. Off for signals, which must be recognised.")]
            [SerializeField] private bool variesPitch;

            public SoundId Sound => sound;
            public AudioClip Clip => clip;
            public float Volume => volume;
            public bool VariesPitch => variesPitch;
        }

        [SerializeField] private Entry[] sounds = Array.Empty<Entry>();

        [Tooltip("How much higher or lower a sound that varies may be. 0.08 = 8%.")]
        [Range(0f, 0.5f)]
        [SerializeField] private float pitchVariation = 0.08f;

        [Tooltip("How far to one side a sound at a side wall is. 0 = always in the centre, 1 = one speaker only.")]
        [Range(0f, 1f)]
        [SerializeField] private float sideAmount = 0.5f;

        [Tooltip("Units from the middle of the arena to its side walls.")]
        [Min(0.01f)]
        [SerializeField] private float arenaHalfWidth = 16f;

        [Tooltip("How many sounds can play at once. One more cuts off the oldest.")]
        [Range(1, 32)]
        [SerializeField] private int voices = 16;

        public float PitchVariation => pitchVariation;
        public float SideAmount => sideAmount;
        public float ArenaHalfWidth => arenaHalfWidth;
        public int Voices => voices;

        /// <summary>The entry of a sound, or null if it has none or its clip is missing.</summary>
        public Entry Find(SoundId sound)
        {
            foreach (Entry entry in sounds)
            {
                if (entry.Sound == sound)
                {
                    return entry.Clip != null ? entry : null;
                }
            }

            return null;
        }

        /// <summary>The sounds that would stay silent, because they have no entry or no clip.</summary>
        public IEnumerable<SoundId> MissingSounds()
        {
            foreach (SoundId sound in Enum.GetValues(typeof(SoundId)))
            {
                if (Find(sound) == null)
                {
                    yield return sound;
                }
            }
        }
    }
}
