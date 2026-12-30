using UnityEngine;

namespace RoughSeas.Core
{
    public class PausedState : GameState
    {
        public PausedState(GameManager game) : base(game)
        {
        }

        public override void OnStateEnter()
        {
            Time.timeScale = 0f;
            game.NotifyPaused();
        }

        public override void OnStateExit()
        {
            Time.timeScale = 1f;
            game.NotifyResumed();
        }
    }
}
