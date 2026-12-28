namespace RoughSeas.Pirates
{
    /// <summary>
    /// The pirate's brain. The state machine and the trained agent both implement it.
    /// </summary>
    public interface IPirateController
    {
        PirateAction DecideAction(PirateShip ship);
    }
}
