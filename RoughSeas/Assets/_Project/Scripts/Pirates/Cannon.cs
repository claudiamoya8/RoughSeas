using System;
using RoughSeas.Common;
using RoughSeas.Ships;
using UnityEngine;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// The pirate's cannon. It aims on its own at the nearest merchant ship, and only fires at close range.
    /// </summary>
    public class Cannon : MonoBehaviour
    {
        [SerializeField] private PirateConfig config;
        [SerializeField] private Cannonball ballPrefab;
        [SerializeField] private LayerMask shipLayers;

        private ObjectPool<Cannonball> ballPool;
        private float reloadTimer;

        /// <summary>
        /// Raised once per shot: true if it sank a merchant ship, false if it was lost.
        /// </summary>
        public event Action<bool> OnShotResolved;

        public bool IsLoaded()
        {
            return reloadTimer <= 0f;
        }

        /// <summary>
        /// Fires if it is loaded and there is a merchant ship in range. Returns whether it has fired.
        /// </summary>
        public bool TryFire()
        {
            Ship target = IsLoaded() ? FindTarget() : null;
            bool canFire = target != null;

            if (canFire)
            {
                FireAt(PredictPosition(target));
            }

            return canFire;
        }

        private void Awake()
        {
            ballPool = new ObjectPool<Cannonball>(ballPrefab);
        }

        private void FixedUpdate()
        {
            reloadTimer = Mathf.Max(0f, reloadTimer - Time.fixedDeltaTime);
        }

        private Ship FindTarget()
        {
            Ship nearest = null;
            float shortestDistance = float.MaxValue;

            Collider[] nearby = Physics.OverlapSphere(transform.position, config.CannonRange, shipLayers, QueryTriggerInteraction.Collide);
            foreach (Collider hull in nearby)
            {
                float distance = Vector3.Distance(transform.position, hull.transform.position);
                if (distance < shortestDistance && hull.TryGetComponent(out MerchantShip ship))
                {
                    nearest = ship;
                    shortestDistance = distance;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Where the target will be when the cannonball arrives, if it keeps sailing straight.
        /// </summary>
        private Vector3 PredictPosition(Ship target)
        {
            Vector3 position = target.transform.position;
            float flightTime = Vector3.Distance(transform.position, position) / config.BallSpeed;
            return position + target.GetVelocity() * flightTime;
        }

        private void FireAt(Vector3 place)
        {
            // The shot is level, so it neither falls short nor flies over the ship.
            Vector3 direction = Vector3.ProjectOnPlane(place - transform.position, Vector3.up).normalized;

            Cannonball ball = ballPool.Get();
            ball.OnResolved += HandleBallResolved;
            ball.Launch(transform.position, direction, config.BallSpeed);
            reloadTimer = config.ReloadTime;
        }

        private void HandleBallResolved(Cannonball ball, bool hit)
        {
            ball.OnResolved -= HandleBallResolved;
            ballPool.Release(ball);
            OnShotResolved?.Invoke(hit);
        }
    }
}
