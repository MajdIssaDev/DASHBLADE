using Dashblade.Flow;
using Dashblade.UI;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08c: the colour of the ending panel's title, from the palette in <c>Docs/ArtStyle.md</c>.</summary>
    public sealed class EndingTitleTests
    {
        [TestCase(EndingResult.Victory, "#F6C667")]
        [TestCase(EndingResult.Defeat, "#E23B4A")]
        public void Victory_IsAmber_DefeatIsCrimson(EndingResult result, string hex)
        {
            Assert.That("#" + ColorUtility.ToHtmlStringRGB(UiPalette.EndingTitle(result)), Is.EqualTo(hex));
        }
    }
}
