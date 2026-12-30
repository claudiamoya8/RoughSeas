using UnityEngine;

namespace RoughSeas.Core
{
    public class PlayingState : GameState
    {
        private bool spawnersStarted;

        public PlayingState(GameManager game) : base(game)
        {
        }

        public override void OnStateEnter()
        {
            Time.timeScale = 1f;

            // The match also comes back to this state after a pause, and then the ships must not start again from the slowest rate.
            if (!spawnersStarted)
            {
                spawnersStarted = true;
                game.StartSpawners();
            }
        }
    }
}
