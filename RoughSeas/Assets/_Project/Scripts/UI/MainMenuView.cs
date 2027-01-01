using RoughSeas.Common;
using RoughSeas.Core;
using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// The first screen of the game: play, on Easy or on Hard, or quit.
    /// Its buttons call OnPlayEasy, OnPlayHard and OnQuit from the Inspector.
    /// </summary>
    public class MainMenuView : MonoBehaviour
    {
        public void OnPlayEasy()
        {
            GameSession.GetInstance().StartMatch(Difficulty.Easy);
        }

        public void OnPlayHard()
        {
            GameSession.GetInstance().StartMatch(Difficulty.Hard);
        }

        public void OnQuit()
        {
            Application.Quit();
        }
    }
}
