namespace RoughSeas.Core
{
    /// <summary>
    /// A moment of the match (State pattern). The context is the GameManager.
    /// </summary>
    public abstract class GameState
    {
        protected readonly GameManager game;

        protected GameState(GameManager game)
        {
            this.game = game;
        }

        public virtual void OnStateEnter()
        {
        }

        public virtual void OnStateExit()
        {
        }

        public virtual void Tick(float deltaTime)
        {
        }
    }
}
