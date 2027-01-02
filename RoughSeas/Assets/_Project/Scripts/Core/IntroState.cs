using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// The conversation before the first match. Time is stopped until it ends or the player skips it.
    /// </summary>
    public class IntroState : GameState
    {
        public IntroState(GameManager game) : base(game)
        {
        }

        public override void OnStateEnter()
        {
            Time.timeScale = 0f;
            game.Story.OnDialogueFinished += HandleDialogueFinished;
            game.Story.PlayIntro();
        }

        public override void OnStateExit()
        {
            game.Story.OnDialogueFinished -= HandleDialogueFinished;
            GameSession.GetInstance().MarkIntroShown();
        }

        private void HandleDialogueFinished()
        {
            game.StartPlaying();
        }
    }
}
