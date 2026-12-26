using System;
using UnityEngine;

namespace Dashblade.Flow
{
    /// <summary>
    /// Thin scene wrapper for the main menu's rules (<see cref="MainMenuPages"/>), on the "Main Menu Flow" object in
    /// MainMenu.unity. The menu view passes button clicks here and follows <see cref="PageChanged"/>; the first Play or
    /// Quit is carried out and every later click is ignored. This component knows nothing about the UI.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuFlow : MonoBehaviour
    {
        private readonly MainMenuPages pages = new MainMenuPages();

        /// <summary>The page that shows: the menu or the Credits (F08c).</summary>
        public MainMenuPage Page => pages.Page;

        /// <summary>Raised with the new page when Credits or Back was accepted.</summary>
        public event Action<MainMenuPage> PageChanged
        {
            add => pages.PageChanged += value;
            remove => pages.PageChanged -= value;
        }

        /// <summary>The Credits button was clicked.</summary>
        public void ShowCredits()
        {
            pages.PressCredits();
        }

        /// <summary>The Back button on the Credits page was clicked.</summary>
        public void Back()
        {
            pages.PressBack();
        }

        /// <summary>
        /// A main-menu button was clicked. Only the first Play or Quit is carried out (Play loads the Arena, Quit stops
        /// Play Mode or closes the game); returns false for every other call, which changes nothing.
        /// </summary>
        public bool Choose(MenuChoice choice)
        {
            if (!pages.TryChoose(choice))
            {
                return false;
            }

            SceneFlow.Carry(choice);
            return true;
        }
    }
}
