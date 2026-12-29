using System;
using RoughSeas.Common;
using RoughSeas.Ships;
using RoughSeas.World;
using UnityEngine;

namespace RoughSeas.Spawning
{
    /// <summary>
    /// The only place where merchant ships are created. When a ship is delivered or sinks, it goes back to the pool.
    /// </summary>
    public class ShipFactory : MonoBehaviour
    {
        [SerializeField] private MerchantShip shipPrefab;

        private ObjectPool<MerchantShip> pool;

        public event Action<MerchantShip> OnShipSpawned;

        private void Awake()
        {
            pool = new ObjectPool<MerchantShip>(shipPrefab);
        }

        /// <summary>
        /// Puts a ship at the exit of a port, ready to sail.
        /// </summary>
        public MerchantShip Create(ShipType type, Port departure, IslandColor destination)
        {
            MerchantShip ship = pool.Get();
            ship.transform.SetPositionAndRotation(departure.SpawnPoint.position, departure.SpawnPoint.rotation);
            ship.Setup(type, destination);
            ship.gameObject.SetActive(true);
            OnShipSpawned?.Invoke(ship);

            // The factory subscribes last, so the others hear that the ship has finished before it goes back to the pool.
            ship.OnDelivered += HandleShipFinished;
            ship.OnSunk += HandleShipSunk;
            return ship;
        }

        private void HandleShipFinished(MerchantShip ship)
        {
            ship.OnDelivered -= HandleShipFinished;
            ship.OnSunk -= HandleShipSunk;
            pool.Release(ship);
        }

        private void HandleShipSunk(MerchantShip ship, SinkCause cause)
        {
            HandleShipFinished(ship);
        }
    }
}
