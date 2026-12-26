using System;
using System.Linq;
using Dashblade.Audio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// F08d: the audio files are in the project with the lengths of the spec and the import settings of CLAUDE.md, and
    /// the two config assets use them as the spec says.
    /// </summary>
    public sealed class AudioAssetTests
    {
        private const string SoundFolder = "Assets/_Game/Audio/SFX/";
        private const string MusicPath = "Assets/_Game/Audio/Music/music_combat.ogg";
        private const string SoundConfigPath = "Assets/_Game/Config/SoundConfig.asset";
        private const string MusicConfigPath = "Assets/_Game/Config/MusicConfig.asset";

        [TestCase("sfx_dash", 0.05f, 1f)]
        [TestCase("sfx_enemy_destroyed", 0.05f, 1f)]
        [TestCase("sfx_shot_destroyed", 0.05f, 1f)]
        [TestCase("sfx_player_hurt", 0.05f, 1f)]
        [TestCase("sfx_player_defeated", 0.05f, 1f)]
        [TestCase("sfx_dash_ready", 0.05f, 1f)]
        [TestCase("sfx_charger_warning", 0.05f, 0.6f)]
        [TestCase("sfx_charger_launch", 0.05f, 1f)]
        [TestCase("sfx_charger_wall_stop", 0.05f, 1f)]
        [TestCase("sfx_turret_charge", 0.05f, 0.6f)]
        [TestCase("sfx_turret_shot", 0.05f, 1f)]
        [TestCase("sfx_group_arrives", 0.05f, 1f)]
        [TestCase("sfx_wave_cleared", 0.05f, 1f)]
        [TestCase("sfx_ui_hover", 0.05f, 1f)]
        [TestCase("sfx_ui_click", 0.05f, 1f)]
        [TestCase("jingle_victory", 2f, 4f)]
        [TestCase("jingle_defeat", 2f, 4f)]
        public void Sound_HasTheRightLengthAndImportSettings(string file, float shortest, float longest)
        {
            string path = SoundFolder + file + ".wav";
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            Assert.That(clip != null, Is.True, $"No sound at {path}.");
            AudioImporterSampleSettings settings = ((AudioImporter)AssetImporter.GetAtPath(path)).defaultSampleSettings;

            Assert.That(clip.length, Is.InRange(shortest, longest), "Seconds");
            Assert.That(clip.channels, Is.EqualTo(1), "Mono");
            Assert.That(settings.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad), "Load Type");
            Assert.That(settings.compressionFormat, Is.EqualTo(AudioCompressionFormat.ADPCM), "Compression Format");
        }

        [Test]
        public void Music_IsStreamingVorbis_TwoToThreeMinutes()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicPath);
            Assert.That(clip != null, Is.True, $"No track at {MusicPath}.");
            AudioImporterSampleSettings settings = ((AudioImporter)AssetImporter.GetAtPath(MusicPath)).defaultSampleSettings;

            Assert.That(clip.length, Is.InRange(120f, 180f), "Seconds");
            Assert.That(settings.loadType, Is.EqualTo(AudioClipLoadType.Streaming), "Load Type");
            Assert.That(settings.compressionFormat, Is.EqualTo(AudioCompressionFormat.Vorbis), "Compression Format");
        }

        [TestCase(SoundId.Dash, "sfx_dash", 0.7f, true)]
        [TestCase(SoundId.EnemyDestroyed, "sfx_enemy_destroyed", 0.7f, true)]
        [TestCase(SoundId.ShotDestroyed, "sfx_shot_destroyed", 0.5f, true)]
        [TestCase(SoundId.PlayerHurt, "sfx_player_hurt", 1f, true)]
        [TestCase(SoundId.PlayerDefeated, "sfx_player_defeated", 1f, false)]
        [TestCase(SoundId.DashReady, "sfx_dash_ready", 0.5f, false)]
        [TestCase(SoundId.ChargerWarning, "sfx_charger_warning", 1f, false)]
        [TestCase(SoundId.ChargerLaunch, "sfx_charger_launch", 0.5f, true)]
        [TestCase(SoundId.ChargerWallStop, "sfx_charger_wall_stop", 0.5f, true)]
        [TestCase(SoundId.TurretCharge, "sfx_turret_charge", 1f, false)]
        [TestCase(SoundId.TurretShot, "sfx_turret_shot", 0.5f, true)]
        [TestCase(SoundId.GroupArrives, "sfx_group_arrives", 0.5f, false)]
        [TestCase(SoundId.WaveCleared, "sfx_wave_cleared", 0.5f, false)]
        [TestCase(SoundId.ButtonHover, "sfx_ui_hover", 0.35f, false)]
        [TestCase(SoundId.ButtonClick, "sfx_ui_click", 0.35f, false)]
        [TestCase(SoundId.VictoryJingle, "jingle_victory", 0.7f, false)]
        [TestCase(SoundId.DefeatJingle, "jingle_defeat", 0.7f, false)]
        public void EverySound_HasItsClipVolumeAndPitch(SoundId sound, string file, float volume, bool varies)
        {
            SoundConfig.Entry entry = Load<SoundConfig>(SoundConfigPath).Find(sound);
            Assert.That(entry, Is.Not.Null, "No entry, or an entry without a clip");
            Assert.That(AssetDatabase.GetAssetPath(entry.Clip), Is.EqualTo(SoundFolder + file + ".wav"));
            Assert.That(entry.Volume, Is.EqualTo(volume).Within(0.001f), "Volume");
            Assert.That(entry.VariesPitch, Is.EqualTo(varies), "Varies Pitch");
        }

        [Test]
        public void SoundConfig_HasTheSpecValues()
        {
            var config = Load<SoundConfig>(SoundConfigPath);
            Assert.That(config.PitchVariation, Is.EqualTo(0.08f).Within(0.0001f), "Pitch Variation");
            Assert.That(config.SideAmount, Is.EqualTo(0.5f).Within(0.0001f), "Side Amount");
            Assert.That(config.ArenaHalfWidth, Is.EqualTo(16f), "Arena Half Width");
            Assert.That(config.Voices, Is.EqualTo(16), "Voices");
        }

        [Test]
        public void MusicConfig_HasTheSpecValues()
        {
            // The volume is not checked: I set it by ear.
            var config = Load<MusicConfig>(MusicConfigPath);
            Assert.That(config.PausedLevel, Is.EqualTo(0.3f).Within(0.0001f), "Paused Level");
            Assert.That(config.ChangeTime, Is.EqualTo(0.2f).Within(0.0001f), "Change Time");
            Assert.That(config.FadeOutTime, Is.EqualTo(0.5f).Within(0.0001f), "Fade Out Time");
        }

        [Test]
        public void MusicConfig_HasItsTrack()
        {
            Assert.That(AssetDatabase.GetAssetPath(Load<MusicConfig>(MusicConfigPath).Track), Is.EqualTo(MusicPath));
        }

        [Test]
        public void AudioBuffer_LeavesSoundsWithinFiftyMilliseconds()
        {
            // All blocks of the buffer together are the longest wait before a sound comes out of Unity.
            AudioSettings.GetDSPBufferSize(out int samples, out int blocks);
            float seconds = (float)samples * blocks / AudioSettings.outputSampleRate;
            Assert.That(seconds, Is.GreaterThan(0f).And.LessThanOrEqualTo(0.05f), $"{blocks} blocks of {samples} samples");
        }

        [Test]
        public void MissingSounds_AreNamed()
        {
            var empty = ScriptableObject.CreateInstance<SoundConfig>();
            try
            {
                Assert.That(empty.Find(SoundId.Dash), Is.Null);
                Assert.That(empty.MissingSounds(), Is.EqualTo(Enum.GetValues(typeof(SoundId)).Cast<SoundId>()));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(empty);
            }
        }

        private static T Load<T>(string path)
            where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.That(asset != null, Is.True, $"No {typeof(T).Name} at {path}.");
            return asset;
        }
    }
}
