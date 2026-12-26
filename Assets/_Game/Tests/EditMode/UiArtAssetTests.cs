using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08c: the interface images and the font are in the project as Docs/ArtStyle.md and the plan say.</summary>
    public sealed class UiArtAssetTests
    {
        private const string ImageFolder = "Assets/_Game/Art/UI/";
        private const string FontFolder = "Assets/_Game/Art/Fonts/";

        [TestCase("menu_background", 1920, 1080, 0)]
        [TestCase("ui_panel", 96, 96, 32)]
        [TestCase("ui_button_normal", 64, 64, 24)]
        [TestCase("ui_button_hover", 64, 64, 24)]
        [TestCase("ui_button_pressed", 64, 64, 24)]
        [TestCase("ui_button_disabled", 64, 64, 24)]
        [TestCase("ui_plate", 48, 48, 16)]
        [TestCase("ui_heart_full", 80, 80, 0)]
        [TestCase("ui_heart_empty", 80, 80, 0)]
        [TestCase("ui_pip_full", 48, 48, 0)]
        [TestCase("ui_pip_empty", 48, 48, 0)]
        [TestCase("ui_bar_frame", 48, 24, 8)]
        [TestCase("ui_bar_fill", 16, 16, 0)]
        [TestCase("ui_title_mark", 900, 40, 0)]
        [TestCase("app_icon", 256, 256, 0)]
        public void Image_HasTheStyleGuideImportSettings(string file, int width, int height, int border)
        {
            string path = ImageFolder + file + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.That(sprite != null, Is.True, $"No sprite at {path}.");
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);

            Assert.That(sprite.texture.width, Is.EqualTo(width), "Width");
            Assert.That(sprite.texture.height, Is.EqualTo(height), "Height");
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(128f), "Pixels Per Unit");
            Assert.That(sprite.border, Is.EqualTo(Vector4.one * border), "Border");
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), "Texture Type");
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), "Sprite Mode");
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), "Filter Mode");
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), "Compression");
            Assert.That(importer.alphaIsTransparency, Is.True, "Alpha Is Transparency");
            Assert.That(importer.mipmapEnabled, Is.False, "Generate Mipmaps");
        }

        [TestCase("ChakraPetch-Bold")]
        [TestCase("ChakraPetch-Medium")]
        public void Font_IsThere_WithItsLicence(string file)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + file + ".ttf");
            Assert.That(font != null, Is.True, $"No font {file} in {FontFolder}.");
            Assert.That(font.dynamic, Is.True, "Dynamic: Unity's default for a font file");

            var licence = AssetDatabase.LoadAssetAtPath<TextAsset>(FontFolder + "OFL.txt");
            Assert.That(licence != null, Is.True, $"No OFL.txt in {FontFolder}.");
            Assert.That(licence.text, Does.Contain("SIL OPEN FONT LICENSE").IgnoreCase);
            Assert.That(licence.text, Does.Contain("Chakra Petch"));
        }
    }
}
