using RoughSeas.Core;
using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// The screen shown while the match is paused.
    /// Its buttons call OnResumeButton, OnReplayButton and OnMenuButton from the Inspector.
    /// </summary>
    public class PauseMenuView : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [Tooltip("What is shown and hidden. It is a child because this object has to stay active to hear the pause.")]
        [SerializeField] private GameObject panel;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            game.OnPaused += HandleGamePaused;
            game.OnResumed += HandleGameResumed;
        }

        private void OnDisable()
        {
            game.OnPaused -= HandleGamePaused;
            game.OnResumed -= HandleGameResumed;
        }

        public void OnResumeButton()
        {
            game.TogglePause();
        }

        public void OnReplayButton()
        {
            game.Replay();
        }

        public void OnMenuButton()
        {
            game.GoToMainMenu();
        }

        private void HandleGamePaused()
        {
            panel.SetActive(true);
        }

        private void HandleGameResumed()
        {
            panel.SetActive(false);
        }
    }
}
