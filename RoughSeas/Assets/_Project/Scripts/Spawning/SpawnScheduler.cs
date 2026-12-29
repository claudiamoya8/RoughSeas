using System.Collections.Generic;
using RoughSeas.Common;
using RoughSeas.Ships;
using RoughSeas.World;
using UnityEngine;

namespace RoughSeas.Spawning
{
    /// <summary>
    /// Decides when and where each ship appears. The longer the match lasts, the closer together they come.
    /// </summary>
    public class SpawnScheduler : MonoBehaviour
    {
        [SerializeField] private ShipFactory factory;
        [SerializeField] private SpawnConfig config;
        [SerializeField] private List<Port> departurePorts;
        [SerializeField] private List<ShipType> shipTypes;

        private bool isRunning;
        private float elapsedTime;
        private float timeToNextShip;

        /// <summary>
        /// Starts from the beginning, with the slowest rate. It can also be called from the component menu, to try it in a sandbox.
        /// </summary>
        [ContextMenu("Begin")]
        public void Begin()
        {
            elapsedTime = 0f;
            timeToNextShip = config.FirstShipDelay;
            isRunning = true;
        }

        public void Stop()
        {
            isRunning = false;
        }

        private void Update()
        {
            if (!isRunning)
            {
                return;
            }

            elapsedTime += Time.deltaTime;
            timeToNextShip -= Time.deltaTime;

            if (timeToNextShip <= 0f)
            {
                SpawnNext();
            }
        }

        private void SpawnNext()
        {
            Port departure = PickFreePort();

            // If ships block every exit, it tries again on the next frame.
            if (departure == null)
            {
                return;
            }

            ShipType type = shipTypes[Random.Range(0, shipTypes.Count)];
            factory.Create(type, departure, PickDestination(departure));
            timeToNextShip = GetCurrentInterval();
        }

        private Port PickFreePort()
        {
            List<Port> freePorts = departurePorts.FindAll(port => port.IsClear());
            return freePorts.Count > 0 ? freePorts[Random.Range(0, freePorts.Count)] : null;
        }

        // Ships always go to another island.
        private IslandColor PickDestination(Port departure)
        {
            List<Port> otherPorts = departurePorts.FindAll(port => port.Color != departure.Color);
            return otherPorts[Random.Range(0, otherPorts.Count)].Color;
        }

        private float GetCurrentInterval()
        {
            int drops = Mathf.FloorToInt(elapsedTime / config.IntervalDropPeriod);
            return Mathf.Max(config.FirstSpawnInterval - drops * config.IntervalDrop, config.MinSpawnInterval);
        }
    }
}
