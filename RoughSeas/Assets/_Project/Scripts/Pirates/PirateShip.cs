using System;
using RoughSeas.Ships;
using RoughSeas.World;
using UnityEngine;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// The pirate ship. It does what its brain decides, without knowing which kind of brain it is.
    /// </summary>
    public class PirateShip : Ship
    {
        [SerializeField] private PirateConfig config;
        [SerializeField] private Collider hull;
        [SerializeField] private Cannon cannon;

        private IPirateController brain;
        private PirateAction action;
        private Vector3 bounceDirection;
        private float bounceTimeLeft;

        public event Action OnRammedShip;
        public event Action OnHitObstacle;

        public void SetBrain(IPirateController brain)
        {
            this.brain = brain;
        }

        protected override void FixedUpdate()
        {
            // Without a brain, the pirate does not move.
            if (brain != null)
            {
                action = brain.DecideAction(this);
                bounceTimeLeft = Mathf.Max(0f, bounceTimeLeft - Time.fixedDeltaTime);
                base.FixedUpdate();

                if (action.Fire)
                {
                    cannon.TryFire();
                }
            }
        }

        protected override Vector3 GetDesiredHeading()
        {
            switch (action.Turn)
            {
                case TurnInput.Left:
                    return -transform.right;
                case TurnInput.Right:
                    return transform.right;
                default:
                    return Heading;
            }
        }

        protected override float GetTargetSpeed()
        {
            float speed = IsBouncing() ? config.MinSpeed : CurrentSpeed + GetAcceleration() * Time.fixedDeltaTime;
            return Mathf.Clamp(speed, config.MinSpeed, config.MaxSpeed);
        }

        protected override float GetTurnRate()
        {
            return IsBouncing() ? 0f : config.TurnRate;
        }

        protected override Vector3 GetDrift()
        {
            return bounceDirection * (config.BounceSpeed * bounceTimeLeft / config.BounceTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out MerchantShip ship))
            {
                ship.Sink(SinkCause.Pirate);
                OnRammedShip?.Invoke();
            }
            else if (other.TryGetComponent(out Hazard _))
            {
                BounceOff(other);
                OnHitObstacle?.Invoke();
            }
        }

        private void OnTriggerStay(Collider other)
        {
            // One push may not be enough to get out of a corner.
            if (other.TryGetComponent(out Hazard _))
            {
                BounceOff(other);
            }
        }

        private void BounceOff(Collider obstacle)
        {
            Transform place = obstacle.transform;
            if (Physics.ComputePenetration(hull, transform.position, transform.rotation, obstacle, place.position, place.rotation, out Vector3 wayOut, out _))
            {
                // Between two obstacles, such as a coast and a rock, it looks for the way out of both.
                Vector3 direction = IsBouncing() ? bounceDirection + wayOut : wayOut;
                bounceDirection = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
                bounceTimeLeft = config.BounceTime;
            }
        }

        /// <summary>
        /// While it bounces off something, the pirate cannot steer.
        /// </summary>
        private bool IsBouncing()
        {
            return bounceTimeLeft > 0f;
        }

        private float GetAcceleration()
        {
            switch (action.Throttle)
            {
                case ThrottleInput.SlowDown:
                    return -config.Acceleration;
                case ThrottleInput.SpeedUp:
                    return config.Acceleration;
                default:
                    return 0f;
            }
        }
    }
}
