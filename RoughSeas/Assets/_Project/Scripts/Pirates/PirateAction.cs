namespace RoughSeas.Pirates
{
    /// <summary>
    /// What the pirate does in one step.
    /// </summary>
    public readonly struct PirateAction
    {
        public TurnInput Turn { get; }
        public ThrottleInput Throttle { get; }
        public bool Fire { get; }

        public PirateAction(TurnInput turn, ThrottleInput throttle, bool fire)
        {
            Turn = turn;
            Throttle = throttle;
            Fire = fire;
        }
    }
}
