using Dashblade.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace Dashblade.UI
{
    /// <summary>
    /// The main menu's panel (F06, F08c), on the "Menu Canvas" in MainMenu.unity. A listener only: it passes button
    /// clicks to <see cref="MainMenuFlow"/>, which decides whether they count, and shows either the menu or the Credits,
    /// whichever the flow says. All texts are plain texts in the scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private MainMenuFlow flow;

        [Tooltip("The control lines, the goal and the buttons Play, Credits and Quit.")]
        [SerializeField] private GameObject menuView;

        [Tooltip("The \"CREDITS\" title, its lines and Back.")]
        [SerializeField] private GameObject creditsView;

        [SerializeField] private Button playButton;

        [SerializeField] private Button creditsButton;

        [SerializeField] private Button quitButton;

        [SerializeField] private Button backButton;

        private void Awake()
        {
            if (flow == null || menuView == null || creditsView == null || playButton == null || creditsButton == null
                || quitButton == null || backButton == null)
            {
                Debug.LogError($"{nameof(MainMenuView)} on '{name}' needs its flow, its two views and its four buttons assigned.", this);
                enabled = false;
                return;
            }

            playButton.onClick.AddListener(OnPlayClicked);
            creditsButton.onClick.AddListener(OnCreditsClicked);
            quitButton.onClick.AddListener(OnQuitClicked);
            backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnEnable()
        {
            if (flow == null)
            {
                return;
            }

            flow.PageChanged += Show;
            Show(flow.Page);
        }

        private void OnDisable()
        {
            if (flow != null)
            {
                flow.PageChanged -= Show;
            }
        }

        private void Show(MainMenuPage page)
        {
            menuView.SetActive(page == MainMenuPage.Menu);
            creditsView.SetActive(page == MainMenuPage.Credits);
        }

        private void OnPlayClicked()
        {
            flow.Choose(MenuChoice.Play);
        }

        private void OnCreditsClicked()
        {
            flow.ShowCredits();
        }

        private void OnQuitClicked()
        {
            flow.Choose(MenuChoice.Quit);
        }

        private void OnBackClicked()
        {
            flow.Back();
        }
    }
}
