using System.Collections.Generic;
using Dashblade.Flow;
using NUnit.Framework;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08c main menu rules: the menu page, the Credits page, and which clicks count.</summary>
    public sealed class MainMenuPagesTests
    {
        private MainMenuPages pages;
        private List<MainMenuPage> shown;

        [SetUp]
        public void SetUp()
        {
            pages = new MainMenuPages();
            shown = new List<MainMenuPage>();
            pages.PageChanged += shown.Add;
        }

        [Test]
        public void New_ShowsTheMenu()
        {
            Assert.That(pages.Page, Is.EqualTo(MainMenuPage.Menu));
            Assert.That(pages.PressBack(), Is.False, "There is nothing to go back to");
            Assert.That(shown, Is.Empty);
        }

        [Test]
        public void Credits_OpensTheCredits()
        {
            Assert.That(pages.PressCredits(), Is.True);
            Assert.That(pages.Page, Is.EqualTo(MainMenuPage.Credits));
            Assert.That(shown, Is.EqualTo(new[] { MainMenuPage.Credits }));
        }

        [Test]
        public void Back_ReturnsToTheMenu()
        {
            pages.PressCredits();

            Assert.That(pages.PressBack(), Is.True);
            Assert.That(pages.Page, Is.EqualTo(MainMenuPage.Menu));
            Assert.That(shown, Is.EqualTo(new[] { MainMenuPage.Credits, MainMenuPage.Menu }));
            Assert.That(pages.TryChoose(MenuChoice.Play), Is.True, "Play works after a look at the Credits");
        }

        [Test]
        public void Credits_TwiceQuickly_OnlyTheFirstCounts()
        {
            Assert.That(pages.PressCredits(), Is.True);
            Assert.That(pages.PressCredits(), Is.False);
            Assert.That(shown, Is.EqualTo(new[] { MainMenuPage.Credits }));
        }

        [TestCase(MenuChoice.Play)]
        [TestCase(MenuChoice.Quit)]
        public void PlayOrQuit_OnTheCredits_IsRefused(MenuChoice choice)
        {
            pages.PressCredits();
            Assert.That(pages.TryChoose(choice), Is.False);

            pages.PressBack();
            Assert.That(pages.TryChoose(choice), Is.True, "The refused click did not use the choice up");
        }

        [TestCase(MenuChoice.Play, MenuChoice.Quit)]
        [TestCase(MenuChoice.Quit, MenuChoice.Play)]
        public void AfterPlayOrQuit_NothingElseCounts(MenuChoice first, MenuChoice second)
        {
            Assert.That(pages.TryChoose(first), Is.True);
            Assert.That(pages.TryChoose(first), Is.False);
            Assert.That(pages.TryChoose(second), Is.False);
            Assert.That(pages.PressCredits(), Is.False);
            Assert.That(pages.Page, Is.EqualTo(MainMenuPage.Menu));
            Assert.That(shown, Is.Empty);
        }
    }
}
