using Dashblade.Flow;
using UnityEngine;

namespace Dashblade.UI
{
    /// <summary>The interface colours from <c>Docs/ArtStyle.md</c>, section 1.</summary>
    public static class UiPalette
    {
        public static readonly Color Ink = new Color32(0x0D, 0x0F, 0x16, 0xFF);
        public static readonly Color Stone = new Color32(0x5A, 0x64, 0x80, 0xFF);
        public static readonly Color Ivory = new Color32(0xF2, 0xE8, 0xD5, 0xFF);
        public static readonly Color Crimson = new Color32(0xE2, 0x3B, 0x4A, 0xFF);
        public static readonly Color Amber = new Color32(0xF6, 0xC6, 0x67, 0xFF);

        /// <summary>The title on the ending panel: amber for a victory, crimson for a defeat.</summary>
        public static Color EndingTitle(EndingResult result)
        {
            return result == EndingResult.Victory ? Amber : Crimson;
        }
    }
}
