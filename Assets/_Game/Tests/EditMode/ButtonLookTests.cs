using System.Reflection;
using System.Text.RegularExpressions;
using Dashblade.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Dashblade.Tests.EditMode
{
    /// <summary>
    /// F08c buttons: one shared look for normal, hover, pressed and disabled. Edit Mode never calls Awake, OnEnable or
    /// OnDisable, so these tests call them themselves.
    /// </summary>
    public sealed class ButtonLookTests
    {
        private static readonly Vector2 LabelRest = new Vector2(0f, 2f);

        private Texture2D texture;
        private ButtonStyle style;
        private GameObject root;
        private Button button;
        private Image block;
        private Text label;
        private ButtonLook look;

        [SetUp]
        public void SetUp()
        {
            texture = new Texture2D(4, 4);
            style = ScriptableObject.CreateInstance<ButtonStyle>();
            foreach (string field in new[] { "normal", "hover", "pressed", "disabled" })
            {
                Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), Vector2.zero);
                sprite.name = field;
                SetReference(style, field, sprite);
            }

            root = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(ButtonLook));
            button = root.GetComponent<Button>();
            block = root.GetComponent<Image>();
            look = root.GetComponent<ButtonLook>();
            label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(root.transform, false);
            label.rectTransform.anchoredPosition = LabelRest;

            SetReference(look, "style", style);
            SetReference(look, "button", button);
            SetReference(look, "block", block);
            SetReference(look, "label", label);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            foreach (string field in new[] { "normal", "hover", "pressed", "disabled" })
            {
                using (var serialized = new SerializedObject(style))
                {
                    Object.DestroyImmediate(serialized.FindProperty(field).objectReferenceValue);
                }
            }

            Object.DestroyImmediate(style);
            Object.DestroyImmediate(texture);
        }

        [TestCase(true, false, false, ButtonState.Normal)]
        [TestCase(true, true, false, ButtonState.Hover)]
        [TestCase(true, true, true, ButtonState.Pressed)]
        [TestCase(true, false, true, ButtonState.Normal, Description = "held, then moved off")]
        [TestCase(false, false, false, ButtonState.Disabled)]
        [TestCase(false, true, true, ButtonState.Disabled)]
        public void Look_FollowsTheCursor(bool usable, bool cursorOn, bool held, ButtonState expected)
        {
            Assert.That(ButtonLook.StateFor(usable, cursorOn, held), Is.EqualTo(expected));
        }

        [Test]
        public void Look_SetsImageTextColourAndDepth()
        {
            Show();
            AssertLook("normal", UiPalette.Ivory, 0f);

            look.OnPointerEnter(Pointer());
            AssertLook("hover", UiPalette.Ink, 0f);

            look.OnPointerDown(Pointer());
            AssertLook("pressed", UiPalette.Ink, 4f);

            look.OnPointerExit(Pointer());
            AssertLook("normal", UiPalette.Ivory, 0f);

            look.OnPointerEnter(Pointer());
            AssertLook("pressed", UiPalette.Ink, 4f);

            look.OnPointerUp(Pointer());
            AssertLook("hover", UiPalette.Ink, 0f);
        }

        [Test]
        public void OtherMouseButtons_DoNotPress()
        {
            Show();
            look.OnPointerEnter(Pointer());
            look.OnPointerDown(Pointer(PointerEventData.InputButton.Right));
            AssertLook("hover", UiPalette.Ink, 0f);
        }

        [Test]
        public void Disabled_HasItsOwnLook()
        {
            button.interactable = false;
            Show();
            look.OnPointerEnter(Pointer());
            AssertLook("disabled", UiPalette.Stone, 0f);
        }

        [Test]
        public void SwitchedOff_ForgetsTheCursor()
        {
            Show();
            look.OnPointerEnter(Pointer());
            look.OnPointerDown(Pointer());
            AssertLook("pressed", UiPalette.Ink, 4f);

            Call("OnDisable");
            Call("OnEnable");
            AssertLook("normal", UiPalette.Ivory, 0f);
        }

        [TestCase("style")]
        [TestCase("button")]
        [TestCase("block")]
        [TestCase("label")]
        public void MissingReference_IsNamed(string field)
        {
            SetReference(look, field, null);
            LogAssert.Expect(LogType.Error, new Regex($"needs its {field} assigned"));
            Show();
            Assert.That(button.enabled && button.interactable, Is.True, "The button still works");
        }

        [Test]
        public void MissingImage_IsNamed()
        {
            using (var serialized = new SerializedObject(style))
            {
                Object.DestroyImmediate(serialized.FindProperty("hover").objectReferenceValue);
            }

            SetReference(style, "hover", null);
            LogAssert.Expect(LogType.Error, new Regex("hover"));
            Show();
        }

        private void Show()
        {
            Call("Awake");
            if (look.enabled)
            {
                Call("OnEnable");
            }
        }

        private void AssertLook(string sprite, Color text, float lower)
        {
            Assert.That(block.sprite != null ? block.sprite.name : "none", Is.EqualTo(sprite), "Image");
            Assert.That(label.color, Is.EqualTo(text), $"Text colour, {sprite}");
            Assert.That(label.rectTransform.anchoredPosition, Is.EqualTo(LabelRest + Vector2.down * lower), $"Text position, {sprite}");
        }

        private static PointerEventData Pointer(PointerEventData.InputButton pressed = PointerEventData.InputButton.Left) =>
            new PointerEventData(null) { button = pressed };

        private void Call(string method)
        {
            MethodInfo found = typeof(ButtonLook).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(found, Is.Not.Null, $"No method '{method}'.");
            found.Invoke(look, null);
        }

        private static void SetReference(Object owner, string field, Object value)
        {
            using (var serialized = new SerializedObject(owner))
            {
                SerializedProperty property = serialized.FindProperty(field);
                Assert.That(property, Is.Not.Null, $"No field '{field}' on {owner.GetType().Name}.");
                property.objectReferenceValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
