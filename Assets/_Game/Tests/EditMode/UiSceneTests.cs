using System;
using System.Collections.Generic;
using System.Linq;
using Dashblade.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// F08c: menu, Credits, HUD and panels in the two scene files. The scenes are opened as preview scenes, so nothing
    /// here can change them.
    /// </summary>
    public sealed class UiSceneTests
    {
        private const string MenuScene = "Assets/_Game/Scenes/MainMenu.unity";
        private const string ArenaScene = "Assets/_Game/Scenes/Arena.unity";
        private const string ImageFolder = "Assets/_Game/Art/UI/";
        private const string FontFolder = "Assets/_Game/Art/Fonts/";
        private const string StylePath = "Assets/_Game/Config/ButtonStyle.asset";
        private const float TopWallHeight = 54f;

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

        [TestCase(MenuScene)]
        [TestCase(ArenaScene)]
        public void EveryText_UsesChakraPetch_AndFitsItsBox(string scenePath)
        {
            var bold = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "ChakraPetch-Bold.ttf");
            var medium = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "ChakraPetch-Medium.ttf");
            Text[] texts = Find<Text>(Open(scenePath));
            Assert.That(texts, Is.Not.Empty);

            foreach (Text text in texts)
            {
                bool heavy = text.name == "Title" || text.GetComponentInParent<Button>(true) != null;
                Assert.That(text.font, Is.SameAs(heavy ? bold : medium), $"Font of '{text.text}'");
                Assert.That(text.fontStyle, Is.EqualTo(FontStyle.Normal), $"The font file is already bold: '{text.text}'");
                Assert.That(text.fontSize, Is.GreaterThanOrEqualTo(28), $"Size of '{text.text}'");
                AssertFits(text);
            }
        }

        [Test]
        public void EndingPanel_HasRoomForBothResults()
        {
            var view = Single<EndingPanelView>(Open(ArenaScene));
            var title = Reference<Text>(view, "title");
            var message = Reference<Text>(view, "message");
            foreach ((string, string) result in new[] { ("VICTORY", "All three waves cleared."), ("DEFEAT", "You lost all three hearts.") })
            {
                (title.text, message.text) = result;
                AssertFits(title);
                AssertFits(message);
            }
        }

        [Test]
        public void EveryButton_UsesTheSharedStyle()
        {
            var style = AssetDatabase.LoadAssetAtPath<ButtonStyle>(StylePath);
            Assert.That(style != null, Is.True, $"No button style at {StylePath}.");
            Assert.That(style.MissingImages(), Is.Empty);
            Assert.That(style.BlockFor(ButtonState.Normal), Is.SameAs(LoadImage("ui_button_normal")));
            Assert.That(style.BlockFor(ButtonState.Hover), Is.SameAs(LoadImage("ui_button_hover")));
            Assert.That(style.BlockFor(ButtonState.Pressed), Is.SameAs(LoadImage("ui_button_pressed")));
            Assert.That(style.BlockFor(ButtonState.Disabled), Is.SameAs(LoadImage("ui_button_disabled")));
            Assert.That(style.PressedDepth, Is.EqualTo(4f));

            Button[] buttons = Find<Button>(Open(MenuScene)).Concat(Find<Button>(Open(ArenaScene))).ToArray();
            Assert.That(buttons.Length, Is.EqualTo(12), "Buttons in the game");
            foreach (Button button in buttons)
            {
                var look = button.GetComponent<ButtonLook>();
                Assert.That(look != null, Is.True, $"{button.name} has the shared look");
                Assert.That(Reference<ButtonStyle>(look, "style"), Is.SameAs(style), button.name);
                Assert.That(Reference<Button>(look, "button"), Is.SameAs(button), button.name);
                Assert.That(Reference<Image>(look, "block"), Is.SameAs(button.GetComponent<Image>()), button.name);
                Assert.That(Reference<Text>(look, "label"), Is.SameAs(button.GetComponentInChildren<Text>(true)), button.name);
                Assert.That(button.transition, Is.EqualTo(Selectable.Transition.None), $"{button.name}: Unity's own tint is off");
                Assert.That(button.navigation.mode, Is.EqualTo(Navigation.Mode.None), $"{button.name}: mouse only");
                AssertShows(button.GetComponent<Image>(), "ui_button_normal", Image.Type.Sliced);
                Assert.That(button.GetComponent<Image>().raycastTarget, Is.True, $"{button.name} takes clicks");
            }
        }

        [Test]
        public void Menu_ShowsPicture()
        {
            var view = Single<MainMenuView>(Open(MenuScene));
            var picture = view.transform.GetChild(0).GetComponent<Image>();
            Assert.That(picture != null, Is.True, "The first thing drawn is the picture");
            Assert.That(picture.rectTransform.anchorMin, Is.EqualTo(Vector2.zero));
            Assert.That(picture.rectTransform.anchorMax, Is.EqualTo(Vector2.one));
            Assert.That(picture.rectTransform.sizeDelta, Is.EqualTo(Vector2.zero), "It fills the canvas");
            AssertShows(picture, "menu_background", Image.Type.Simple);
            Assert.That(picture.raycastTarget, Is.False);
        }

        [Test]
        public void Menu_ShowsTitleAndSmallPanel()
        {
            var view = Single<MainMenuView>(Open(MenuScene));
            var menu = Reference<GameObject>(view, "menuView");
            var panel = (RectTransform)menu.transform.parent;

            Assert.That(panel.rect.width * panel.rect.height / (1920f * 1080f), Is.LessThanOrEqualTo(0.3f), "Share of the picture");
            Assert.That(menu.activeSelf, Is.True, "The menu shows first");
            Assert.That(TextsOutsideButtons(menu), Is.EqualTo(new[]
            {
                "WASD or arrow keys: move", "Mouse: aim", "Left-click: dash and slash", "Clear all three waves. You have three hearts.",
            }));
            Assert.That(ButtonTexts(menu), Is.EqualTo(new[] { "Play", "Credits", "Quit" }));

            Text title = Find<Text>(new[] { view.gameObject }).Single(t => t.text == "DASHBLADE");
            Assert.That(title.transform.IsChildOf(panel), Is.False, "The title stands on the picture");
            Assert.That(Find<Image>(new[] { view.gameObject }).Count(i => i.sprite == LoadImage("ui_title_mark")), Is.EqualTo(1), "Title mark");
        }

        [TestCase("playButton", "Play")]
        [TestCase("creditsButton", "Credits")]
        [TestCase("quitButton", "Quit")]
        [TestCase("backButton", "Back")]
        public void MenuButtons_DoWhatTheirLabelSays(string field, string label)
        {
            var button = Reference<Button>(Single<MainMenuView>(Open(MenuScene)), field);
            Assert.That(button.GetComponentInChildren<Text>(true).text, Is.EqualTo(label));
        }

        [Test]
        public void Credits_NameEveryoneInTheAssetLog()
        {
            var credits = Reference<GameObject>(Single<MainMenuView>(Open(MenuScene)), "creditsView");
            Assert.That(credits.activeSelf, Is.False, "The menu shows first");
            Assert.That(ButtonTexts(credits), Is.EqualTo(new[] { "Back" }));

            string[] texts = TextsOutsideButtons(credits).Select(t => t.Replace('\n', ' ')).ToArray();
            Assert.That(texts.Length, Is.EqualTo(7), "A title and six entries");
            Assert.That(texts[0], Is.EqualTo("CREDITS"));
            Assert.That(texts.Skip(1), Is.EqualTo(new[]
            {
                "Design and direction: MajdIssaDev",
                "Code, drawn art and sounds: Claude Code (Claude Opus)",
                "Hero, enemies and backgrounds: images made with AI (ChatGPT)",
                "Music: made with AI (Gemini)",
                "Font: Chakra Petch, OFL-1.1, (c) 2018 The Chakra Petch Project Authors",
                "Made with Unity",
            }));
        }

        [Test]
        public void Credits_HaveNoOpenEntry()
        {
            var credits = Reference<GameObject>(Single<MainMenuView>(Open(MenuScene)), "creditsView");
            Assert.That(TextsOutsideButtons(credits), Has.None.Contains("[?]"));
        }

        [Test]
        public void Back_CoversNoOtherButton()
        {
            AssertBackIsFree(Single<MainMenuView>(Open(MenuScene)), "menuView");
            AssertBackIsFree(Single<PauseMenuView>(Open(ArenaScene)), "buttonsView");
        }

        [Test]
        public void Hud_ShowsHeartsPipsAndBar_InsideTheTopWall()
        {
            var hud = Single<HudView>(Open(ArenaScene));
            var row = (RectTransform)hud.transform.GetChild(0);
            Assert.That(row.rect.height, Is.EqualTo(TopWallHeight));

            Image[] hearts = References<Image>(hud, "heartFills");
            Image[] pips = References<Image>(hud, "wavePips");
            AssertFullOverEmpty(hearts, "ui_heart_full", "ui_heart_empty", 40f);
            AssertFullOverEmpty(pips, "ui_pip_full", "ui_pip_empty", 24f);

            var fill = Reference<RectTransform>(hud, "dashBarFill");
            AssertShows(fill.GetComponent<Image>(), "ui_bar_fill", Image.Type.Simple);
            var frame = fill.parent.parent.GetComponent<Image>();
            AssertShows(frame, "ui_bar_frame", Image.Type.Sliced);
            Assert.That(frame.rectTransform.rect.size, Is.EqualTo(new Vector2(240f, 24f)), "Dash bar");
            Assert.That(((RectTransform)fill.parent).rect.size, Is.EqualTo(new Vector2(232f, 16f)), "Its fill stays inside the frame");
            Assert.That(fill.anchorMin, Is.EqualTo(Vector2.zero));
            Assert.That(fill.sizeDelta, Is.EqualTo(Vector2.zero), "The share alone decides the fill's width");

            Image[] images = Find<Image>(new[] { hud.gameObject });
            Assert.That(images.Count(i => i.sprite == LoadImage("ui_plate")), Is.EqualTo(3), "Plates");
            foreach (Graphic graphic in Find<Graphic>(new[] { hud.gameObject }))
            {
                Assert.That(graphic.raycastTarget, Is.False, $"{graphic.name} takes no clicks");
                Rect place = PlaceIn(row, graphic.rectTransform);
                Assert.That(place.yMin, Is.GreaterThanOrEqualTo(row.rect.yMin), $"{graphic.name} stays off the floor");
                Assert.That(place.yMax, Is.LessThanOrEqualTo(row.rect.yMax), $"{graphic.name} stays in the picture");
            }
        }

        [Test]
        public void Panels_ShareOneLook()
        {
            GameObject[] menu = Open(MenuScene);
            GameObject[] arena = Open(ArenaScene);
            var panels = new Dictionary<string, Transform>
            {
                ["menu"] = Reference<GameObject>(Single<MainMenuView>(menu), "menuView").transform.parent,
                ["pause"] = Reference<GameObject>(Single<PauseMenuView>(arena), "buttonsView").transform.parent,
                ["ending"] = Reference<Text>(Single<EndingPanelView>(arena), "title").transform.parent,
            };
            foreach (KeyValuePair<string, Transform> panel in panels)
            {
                AssertShows(panel.Value.GetComponent<Image>(), "ui_panel", Image.Type.Sliced);
            }

            CanvasScaler[] scalers = Find<CanvasScaler>(menu).Concat(Find<CanvasScaler>(arena)).ToArray();
            Assert.That(scalers.Length, Is.EqualTo(4), "Canvases");
            Assert.That(scalers.Select(s => s.referencePixelsPerUnit), Is.All.EqualTo(128f));
        }

        [Test]
        public void NoImage_IsAPlainBox()
        {
            // The black layer behind a panel is the style guide's one exception.
            IEnumerable<Image> plain = Find<Image>(Open(MenuScene)).Concat(Find<Image>(Open(ArenaScene)))
                .Where(i => i.sprite == null && i.name != "Dim");
            Assert.That(plain.Select(i => i.name), Is.Empty);
        }

        [Test]
        public void PauseAndEnding_KeepTheirTexts()
        {
            GameObject[] arena = Open(ArenaScene);
            var pause = Single<PauseMenuView>(arena);
            var buttons = Reference<GameObject>(pause, "buttonsView");
            var controls = Reference<GameObject>(pause, "controlsView");
            Assert.That(TextsOutsideButtons(buttons), Is.EqualTo(new[] { "PAUSED" }));
            Assert.That(ButtonTexts(buttons), Is.EqualTo(new[] { "Resume", "Controls", "Menu", "Quit" }));
            Assert.That(TextsOutsideButtons(controls), Is.EqualTo(new[]
            {
                "CONTROLS", "WASD or arrow keys: move", "Mouse: aim", "Left-click: dash and slash",
            }));
            Assert.That(ButtonTexts(controls), Is.EqualTo(new[] { "Back" }));

            Transform ending = Reference<Text>(Single<EndingPanelView>(arena), "title").transform.parent;
            Assert.That(ButtonTexts(ending.gameObject), Is.EqualTo(new[] { "Retry", "Menu", "Quit" }));
        }

        [Test]
        public void Icon_IsTheHero()
        {
            Texture2D[] icons = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            Assert.That(icons.Length, Is.GreaterThan(0));
            Assert.That(icons[0], Is.SameAs(AssetDatabase.LoadAssetAtPath<Texture2D>(ImageFolder + "app_icon.png")), "Default icon");
        }

        private GameObject[] Open(string path)
        {
            Scene scene = EditorSceneManager.OpenPreviewScene(path);
            opened.Add(scene);
            return scene.GetRootGameObjects();
        }

        private static T[] Find<T>(IEnumerable<GameObject> roots) where T : Component =>
            roots.SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        private static T Single<T>(GameObject[] roots) where T : Component
        {
            T[] found = Find<T>(roots);
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static string[] ButtonTexts(GameObject view) =>
            view.GetComponentsInChildren<Button>(true).Select(b => b.GetComponentInChildren<Text>(true).text).ToArray();

        private static string[] TextsOutsideButtons(GameObject view) =>
            view.GetComponentsInChildren<Text>(true).Where(t => t.GetComponentInParent<Button>(true) == null).Select(t => t.text).ToArray();

        /// <summary>
        /// Letters are rounded to whole pixels, so a text can be slightly wider in a small window than here. With wrapping
        /// on, its last word would then move to a new line outside the box and disappear. A line that is slightly too tall
        /// would disappear as a whole.
        /// </summary>
        private static void AssertFits(Text text)
        {
            Assert.That(text.horizontalOverflow, Is.EqualTo(HorizontalWrapMode.Overflow), $"'{text.text}' never drops a word");
            Assert.That(text.verticalOverflow, Is.EqualTo(VerticalWrapMode.Overflow), $"'{text.text}' never drops a line");
            Assert.That(text.preferredWidth, Is.LessThanOrEqualTo(text.rectTransform.rect.width), $"Width of '{text.text}'");
            Assert.That(text.preferredHeight, Is.LessThanOrEqualTo(text.rectTransform.rect.height), $"Height of '{text.text}'");
        }

        private static void AssertShows(Image image, string file, Image.Type type)
        {
            Assert.That(image.sprite != null, Is.True, $"{image.name} shows an image");
            Assert.That(image.sprite, Is.SameAs(LoadImage(file)), $"{image.name} image");
            Assert.That(image.type, Is.EqualTo(type), $"{image.name} type");
            Assert.That(image.color, Is.EqualTo(Color.white), $"{image.name} colour (white shows the art's own colours)");
        }

        private static void AssertFullOverEmpty(Image[] full, string fullFile, string emptyFile, float size)
        {
            Assert.That(full.Length, Is.EqualTo(3), fullFile);
            float before = float.NegativeInfinity;
            foreach (Image image in full)
            {
                var empty = image.transform.parent.GetComponent<Image>();
                AssertShows(image, fullFile, Image.Type.Simple);
                AssertShows(empty, emptyFile, Image.Type.Simple);
                Assert.That(empty.rectTransform.rect.size, Is.EqualTo(Vector2.one * size), emptyFile);
                Assert.That(image.rectTransform.rect.size, Is.EqualTo(Vector2.one * size), fullFile);
                Assert.That(empty.transform.localPosition.x, Is.GreaterThan(before), "Left to right");
                before = empty.transform.localPosition.x;
            }
        }

        private static void AssertBackIsFree(Component view, string buttonsView)
        {
            var back = Reference<Button>(view, "backButton");
            var others = Reference<GameObject>(view, buttonsView);
            var panel = (RectTransform)others.transform.parent;
            Rect place = PlaceIn(panel, (RectTransform)back.transform);
            Rect inside = panel.rect;
            Assert.That(inside.Contains(place.min) && inside.Contains(place.max), Is.True, "Back is on the panel");
            foreach (Button other in others.GetComponentsInChildren<Button>(true))
            {
                Assert.That(place.Overlaps(PlaceIn(panel, (RectTransform)other.transform)), Is.False, $"{view.GetType().Name}: Back covers {other.name}");
            }
        }

        /// <summary>Adds up local positions, because a canvas that is not drawn has scale 0.</summary>
        private static Rect PlaceIn(RectTransform ancestor, RectTransform item)
        {
            Rect place = item.rect;
            for (Transform step = item; step != ancestor; step = step.parent)
            {
                place.position += (Vector2)step.localPosition;
            }

            return place;
        }

        private static Sprite LoadImage(string file)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ImageFolder + file + ".png");
            Assert.That(sprite != null, Is.True, $"No image {file}.");
            return sprite;
        }

        private static T Reference<T>(Object owner, string field) where T : Object
        {
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                var value = property.objectReferenceValue as T;
                Assert.That(value != null, Is.True, $"'{field}' on {owner.GetType().Name} is empty.");
                return value;
            }
        }

        private static T[] References<T>(Object owner, string field) where T : Object
        {
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                T[] values = Enumerable.Range(0, property.arraySize).Select(i => property.GetArrayElementAtIndex(i).objectReferenceValue as T).ToArray();
                Assert.That(values, Is.Not.Empty.And.None.Null, $"'{field}' on {owner.GetType().Name}");
                return values;
            }
        }
    }
}
