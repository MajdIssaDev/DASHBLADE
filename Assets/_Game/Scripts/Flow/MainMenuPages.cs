using System;

namespace Dashblade.Flow
{
    /// <summary>What the main menu's panel shows (F08c).</summary>
    public enum MainMenuPage
    {
        /// <summary>The controls, the goal and the buttons Play, Credits and Quit.</summary>
        Menu,

        /// <summary>Who and what made the game, and the button Back.</summary>
        Credits,
    }

    /// <summary>
    /// The main menu's rules (F06, F08c), without any scene objects: which page shows, and that only the first Play or
    /// Quit counts. Every call that is not allowed on the current page returns false and changes nothing; after Play or
    /// Quit nothing is allowed any more.
    /// </summary>
    public sealed class MainMenuPages
    {
        private readonly ChoiceLatch latch = new ChoiceLatch(MenuChoice.Play, MenuChoice.Quit);

        /// <summary>The page that shows. A new menu always opens on <see cref="MainMenuPage.Menu"/>.</summary>
        public MainMenuPage Page { get; private set; } = MainMenuPage.Menu;

        /// <summary>Raised with the new page on every change.</summary>
        public event Action<MainMenuPage> PageChanged;

        /// <summary>The Credits button, on the menu page.</summary>
        public bool PressCredits()
        {
            return Switch(MainMenuPage.Menu, MainMenuPage.Credits);
        }

        /// <summary>The Back button, on the Credits page.</summary>
        public bool PressBack()
        {
            return Switch(MainMenuPage.Credits, MainMenuPage.Menu);
        }

        /// <summary>
        /// The Play or Quit button, on the menu page. True only for the first of them; the caller then carries it out.
        /// </summary>
        public bool TryChoose(MenuChoice choice)
        {
            return Page == MainMenuPage.Menu && latch.TryChoose(choice);
        }

        private bool Switch(MainMenuPage from, MainMenuPage to)
        {
            if (Page != from || latch.HasChosen)
            {
                return false;
            }

            Page = to;
            PageChanged?.Invoke(to);
            return true;
        }
    }
}
