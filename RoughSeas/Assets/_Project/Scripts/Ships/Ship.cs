using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// What merchant ships and the pirate have in common: they sail on the water and turn little by little.
    /// Each subclass decides where to go and how fast.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Ship : MonoBehaviour
    {
        private Rigidbody body;

        protected Vector3 Heading => transform.forward;
        protected float CurrentSpeed { get; private set; }

        public Vector3 GetVelocity()
        {
            return Heading * CurrentSpeed + GetDrift();
        }

        protected abstract Vector3 GetDesiredHeading();
        protected abstract float GetTargetSpeed();

        /// <summary>
        /// Degrees per second.
        /// </summary>
        protected abstract float GetTurnRate();

        /// <summary>
        /// Movement on top of sailing forwards, such as bouncing off a rock.
        /// </summary>
        protected virtual Vector3 GetDrift()
        {
            return Vector3.zero;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        protected virtual void FixedUpdate()
        {
            Move(Time.fixedDeltaTime);
        }

        private void Move(float deltaTime)
        {
            // Ships stay level, whatever the height of the point they head for.
            Vector3 desiredHeading = Vector3.ProjectOnPlane(GetDesiredHeading(), Vector3.up);
            Quaternion desiredRotation = Quaternion.LookRotation(desiredHeading);
            Quaternion rotation = Quaternion.RotateTowards(body.rotation, desiredRotation, GetTurnRate() * deltaTime);
            CurrentSpeed = GetTargetSpeed();

            Vector3 velocity = rotation * Vector3.forward * CurrentSpeed + GetDrift();

            body.MoveRotation(rotation);
            body.MovePosition(body.position + velocity * deltaTime);
        }
    }
}
