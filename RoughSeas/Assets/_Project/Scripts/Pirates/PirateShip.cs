using RoughSeas.Ships;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// The pirate ship. It does what its brain decides, without knowing which kind of brain it is.
    /// </summary>
    public class PirateShip : Ship
    {
        private IPirateController brain;

        public void SetBrain(IPirateController brain)
        {
            this.brain = brain;
        }
    }
}
