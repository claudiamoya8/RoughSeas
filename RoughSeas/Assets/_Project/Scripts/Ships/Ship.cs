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
            return Heading * CurrentSpeed;
        }

        protected abstract Vector3 GetDesiredHeading();
        protected abstract float GetTargetSpeed();

        /// <summary>
        /// Degrees per second.
        /// </summary>
        protected abstract float GetTurnRate();

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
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

            body.MoveRotation(rotation);
            body.MovePosition(body.position + rotation * Vector3.forward * (CurrentSpeed * deltaTime));
        }
    }
}
