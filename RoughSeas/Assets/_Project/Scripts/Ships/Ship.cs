using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// What merchant ships and the pirate have in common.
    /// </summary>
    public abstract class Ship : MonoBehaviour
    {
        protected Vector3 Heading { get; private set; }
        protected float CurrentSpeed { get; private set; }

        public Vector3 GetVelocity()
        {
            return Heading * CurrentSpeed;
        }
    }
}
