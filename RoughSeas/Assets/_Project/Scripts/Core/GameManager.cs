using System;
using RoughSeas.Spawning;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RoughSeas.Core
{
    /// <summary>
    /// Runs the match. It is always in one state: intro, playing, paused or game over.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const string MainMenuScene = "MainMenu";

        [SerializeField] private MatchStats stats;
        [SerializeField] private SpawnScheduler scheduler;
        [SerializeField] private PirateSpawner pirateSpawner;
        [SerializeField] private StoryDirector story;
        [SerializeField] private InputActionReference pauseAction;

        private GameState introState;
        private GameState playingState;
        private GameState pausedState;
        private GameState currentState;

        public MatchStats Stats => stats;
        public StoryDirector Story => story;

        public event Action OnPaused;
        public event Action OnResumed;
        public event Action<MatchResult> OnMatchEnded;

        private void Awake()
        {
            introState = new IntroState(this);
            playingState = new PlayingState(this);
            pausedState = new PausedState(this);
        }

        private void OnEnable()
        {
            stats.OnVictory += HandleVictory;
            stats.OnDefeat += HandleDefeat;
            pauseAction.action.performed += HandlePauseInput;
            pauseAction.action.Enable();
        }

        private void OnDisable()
        {
            stats.OnVictory -= HandleVictory;
            stats.OnDefeat -= HandleDefeat;
            pauseAction.action.performed -= HandlePauseInput;
            pauseAction.action.Disable();
        }

        private void Start()
        {
            ChangeState(GameSession.GetInstance().IntroShown ? playingState : introState);
        }

        private void Update()
        {
            currentState.Tick(Time.deltaTime);
        }

        public void ChangeState(GameState newState)
        {
            if (newState == null || newState == currentState)
            {
                return;
            }

            currentState?.OnStateExit();
            currentState = newState;
            currentState.OnStateEnter();
        }

        public void StartPlaying()
        {
            ChangeState(playingState);
        }

        /// <summary>
        /// Pauses the match or resumes it. Before it starts and once it is over, it does nothing.
        /// </summary>
        public void TogglePause()
        {
            if (currentState == playingState)
            {
                ChangeState(pausedState);
            }
            else if (currentState == pausedState)
            {
                ChangeState(playingState);
            }
        }

        public void Replay()
        {
            LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMainMenu()
        {
            LoadScene(MainMenuScene);
        }

        public void StartSpawners()
        {
            scheduler.Begin();
            pirateSpawner.Begin(GameSession.GetInstance().Difficulty);
        }

        public void StopSpawners()
        {
            scheduler.Stop();
            pirateSpawner.Stop();
        }

        public void FinishMatch(MatchResult result)
        {
            OnMatchEnded?.Invoke(result);
        }

        public void NotifyPaused()
        {
            OnPaused?.Invoke();
        }

        public void NotifyResumed()
        {
            OnResumed?.Invoke();
        }

        private void HandleVictory()
        {
            ChangeState(new GameOverState(this, true));
        }

        private void HandleDefeat()
        {
            ChangeState(new GameOverState(this, false));
        }

        private void HandlePauseInput(InputAction.CallbackContext context)
        {
            TogglePause();
        }

        private void LoadScene(string sceneName)
        {
            // Time is stopped when the match is paused or over, and it would stay stopped in the next scene.
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
