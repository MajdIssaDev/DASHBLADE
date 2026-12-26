using UnityEngine;

namespace Dashblade.Audio
{
    /// <summary>
    /// The combat track and how it behaves (F08d). The asset lives at Assets/_Game/Config/MusicConfig.asset. The times
    /// are real seconds, because game time stands still in pause.
    /// </summary>
    [CreateAssetMenu(fileName = "MusicConfig", menuName = "Dashblade/Music Config")]
    public sealed class MusicConfig : ScriptableObject
    {
        [Tooltip("The track; it repeats until the run ends.")]
        [SerializeField] private AudioClip track;

        [Range(0f, 1f)]
        [SerializeField] private float volume = 0.35f;

        [Tooltip("The part of the volume that is left while paused. 0.3 = 30%.")]
        [Range(0f, 1f)]
        [SerializeField] private float pausedLevel = 0.3f;

        [Tooltip("Seconds to get quieter when pausing, and back when resuming.")]
        [Min(0f)]
        [SerializeField] private float changeTime = 0.2f;

        [Tooltip("Seconds from victory or defeat until the music is silent.")]
        [Min(0f)]
        [SerializeField] private float fadeOutTime = 0.5f;

        public AudioClip Track => track;
        public float Volume => volume;
        public float PausedLevel => pausedLevel;
        public float ChangeTime => changeTime;
        public float FadeOutTime => fadeOutTime;
    }
}
