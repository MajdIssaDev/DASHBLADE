using System.Collections.Generic;
using System.Linq;
using Dashblade.Audio;
using Dashblade.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// F08d: the sounds and the music are connected in the two scene files. The scenes are opened as preview scenes, so
    /// nothing here can change them.
    /// </summary>
    public sealed class AudioSceneTests
    {
        private const string MenuScene = "Assets/_Game/Scenes/MainMenu.unity";
        private const string ArenaScene = "Assets/_Game/Scenes/Arena.unity";

        private readonly List<Scene> opened = new List<Scene>();

        [TearDown]
        public void CloseScenes()
        {
            foreach (Scene scene in opened)
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }

            opened.Clear();
        }

        [TestCase(MenuScene, 4)]
        [TestCase(ArenaScene, 8)]
        public void EveryButton_HasItsSounds(string scenePath, int count)
        {
            Scene scene = Open(scenePath);
            var player = Single<SoundPlayer>(scene);
            Button[] buttons = Find<Button>(scene);
            Assert.That(buttons.Length, Is.EqualTo(count));

            foreach (Button button in buttons)
            {
                Assert.That(button.TryGetComponent(out ButtonSound sound), Is.True, $"No {nameof(ButtonSound)} on '{button.name}'");
                Assert.That(Reference(sound, "button"), Is.SameAs(button), $"Button of '{button.name}'");
                Assert.That(Reference(sound, "sounds"), Is.SameAs(player), $"Sounds of '{button.name}'");
            }
        }

        [TestCase(MenuScene)]
        [TestCase(ArenaScene)]
        public void SoundPlayer_UsesTheSharedConfig(string scenePath)
        {
            var config = AssetDatabase.LoadAssetAtPath<SoundConfig>("Assets/_Game/Config/SoundConfig.asset");
            Assert.That(config != null, Is.True, "No SoundConfig.asset");
            Assert.That(Reference(Single<SoundPlayer>(Open(scenePath)), "config"), Is.SameAs(config));
        }

        [Test]
        public void Arena_HasSoundsAndMusic()
        {
            Scene scene = Open(ArenaScene);
            var sounds = Single<ArenaSounds>(scene);
            foreach (string field in new[] { "sounds", "run", "ending", "dash", "health" })
            {
                Assert.That(Reference(sounds, field) != null, Is.True, $"{nameof(ArenaSounds)}: {field}");
            }

            var music = Single<CombatMusic>(scene);
            foreach (string field in new[] { "config", "run", "pause" })
            {
                Assert.That(Reference(music, field) != null, Is.True, $"{nameof(CombatMusic)}: {field}");
            }
        }

        [Test]
        public void Menu_HasNoMusic()
        {
            Scene scene = Open(MenuScene);
            Assert.That(Find<CombatMusic>(scene), Is.Empty);
            Assert.That(Find<AudioSource>(scene), Is.Empty);
        }

        [TestCase(MenuScene)]
        [TestCase(ArenaScene)]
        public void EachScene_HasOneListener(string scenePath)
        {
            Assert.That(Find<AudioListener>(Open(scenePath)).Length, Is.EqualTo(1));
        }

        private static Object Reference(Object owner, string field)
        {
            SerializedProperty property = new SerializedObject(owner).FindProperty(field);
            Assert.That(property, Is.Not.Null, $"{owner.GetType().Name} has no field '{field}'");
            return property.objectReferenceValue;
        }

        private static T Single<T>(Scene scene)
            where T : Component
        {
            T[] found = Find<T>(scene);
            Assert.That(found.Length, Is.EqualTo(1), $"Number of {typeof(T).Name} in {scene.path}");
            return found[0];
        }

        private static T[] Find<T>(Scene scene)
            where T : Component
        {
            return scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
        }

        private Scene Open(string path)
        {
            Scene scene = EditorSceneManager.OpenPreviewScene(path);
            opened.Add(scene);
            return scene;
        }
    }
}
