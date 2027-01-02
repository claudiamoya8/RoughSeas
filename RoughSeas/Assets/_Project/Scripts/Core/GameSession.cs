using RoughSeas.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoughSeas.Core
{
    /// <summary>
    /// What must not be lost when the scene changes: the difficulty chosen in the menu and whether the intro has been shown.
    /// It is the only Singleton of the game, and it is a plain class because it needs nothing from any scene.
    /// </summary>
    public class GameSession
    {
        private const string GameScene = "Game";

        private static GameSession instance;

        public Difficulty Difficulty { get; private set; } = Difficulty.Easy;
        public bool IntroShown { get; private set; }

        private GameSession()
        {
        }

        public static GameSession GetInstance()
        {
            if (instance == null)
            {
                instance = new GameSession();
            }

            return instance;
        }

        /// <summary>
        /// Opens the Game scene. The difficulty is kept until another one is chosen, so playing again does not change it.
        /// </summary>
        public void StartMatch(Difficulty difficulty)
        {
            Difficulty = difficulty;
            SceneManager.LoadScene(GameScene);
        }

        public void MarkIntroShown()
        {
            IntroShown = true;
        }

        // The editor keeps static fields from one Play to the next, and each Play has to start like a new game.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            instance = null;
        }
    }
}
