using UnityEngine;
using UnityEngine.InputSystem;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// A brain for testing the pirate by hand, with the arrow keys and the space bar. The state machine will replace it.
    /// </summary>
    [RequireComponent(typeof(PirateShip))]
    public class KeyboardPirateController : MonoBehaviour, IPirateController
    {
        public PirateAction DecideAction(PirateShip ship)
        {
            return new PirateAction(ReadTurn(), ReadThrottle(), IsPressed(Key.Space));
        }

        private void Awake()
        {
            GetComponent<PirateShip>().SetBrain(this);
        }

        private static TurnInput ReadTurn()
        {
            if (IsPressed(Key.LeftArrow))
            {
                return TurnInput.Left;
            }

            return IsPressed(Key.RightArrow) ? TurnInput.Right : TurnInput.Straight;
        }

        private static ThrottleInput ReadThrottle()
        {
            if (IsPressed(Key.UpArrow))
            {
                return ThrottleInput.SpeedUp;
            }

            return IsPressed(Key.DownArrow) ? ThrottleInput.SlowDown : ThrottleInput.Keep;
        }

        private static bool IsPressed(Key key)
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard[key].isPressed;
        }
    }
}
