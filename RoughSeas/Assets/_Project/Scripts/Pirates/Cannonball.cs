using System;
using RoughSeas.Common;
using RoughSeas.Ships;
using RoughSeas.World;
using UnityEngine;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// A cannonball. It flies in a straight line until it hits a merchant ship or an obstacle, or falls into the sea.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Cannonball : MonoBehaviour, IPoolable
    {
        [Tooltip("Seconds until it falls into the sea.")]
        [SerializeField] private float flightTime = 1f;

        private Rigidbody body;
        private Vector3 direction;
        private float speed;
        private float timeLeft;

        public event Action<Cannonball, bool> OnResolved;

        public void Launch(Vector3 origin, Vector3 direction, float speed)
        {
            this.direction = direction;
            this.speed = speed;
            transform.position = origin;
            gameObject.SetActive(true);
        }

        public void OnTakenFromPool()
        {
            timeLeft = flightTime;
        }

        public void OnReturnedToPool()
        {
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            body.MovePosition(body.position + direction * (speed * Time.fixedDeltaTime));
            timeLeft -= Time.fixedDeltaTime;

            if (timeLeft <= 0f)
            {
                Resolve(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // It can touch two things at the same time, but it only hits the first one.
            if (!gameObject.activeSelf)
            {
                return;
            }

            if (other.TryGetComponent(out MerchantShip ship))
            {
                ship.Sink(SinkCause.Cannonball);
                Resolve(true);
            }
            else if (other.TryGetComponent(out Hazard _))
            {
                Resolve(false);
            }
        }

        private void Resolve(bool hit)
        {
            gameObject.SetActive(false);
            OnResolved?.Invoke(this, hit);
        }
    }
}
