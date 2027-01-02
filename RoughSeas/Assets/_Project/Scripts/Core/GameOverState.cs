using UnityEngine;

namespace RoughSeas.Core
{
    public class GameOverState : GameState
    {
        private readonly bool won;

        public GameOverState(GameManager game, bool won) : base(game)
        {
            this.won = won;
        }

        public override void OnStateEnter()
        {
            Time.timeScale = 0f;
            game.StopSpawners();
            game.FinishMatch(game.Stats.BuildResult(won));
            game.Story.PlayEnding(won);
        }
    }
}
