using System;
using RoughSeas.Common;
using RoughSeas.Pirates;
using UnityEngine;

namespace RoughSeas.Spawning
{
    /// <summary>
    /// Brings the pirate into the match when its time comes, always at the same point on the edge of the map.
    /// </summary>
    public class PirateSpawner : MonoBehaviour
    {
        [SerializeField] private SpawnConfig config;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private LayerMask shipLayers;

        private Difficulty difficulty;
        private bool isRunning;
        private float timeLeft;

        public event Action<PirateShip> OnPirateSpawned;

        public void Begin(Difficulty difficulty)
        {
            this.difficulty = difficulty;
            timeLeft = config.PirateArrivalTime;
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

            timeLeft -= Time.deltaTime;

            // If there is a ship too close, it tries again on the next frame, so nobody sinks without a chance to escape.
            if (timeLeft <= 0f && IsClear())
            {
                SpawnPirate();
            }
        }

        private void SpawnPirate()
        {
            Stop();
            PirateShip pirate = Instantiate(config.GetPiratePrefab(difficulty), spawnPoint.position, spawnPoint.rotation);
            OnPirateSpawned?.Invoke(pirate);
        }

        private bool IsClear()
        {
            // Ship colliders are triggers, so the query has to include them.
            return !Physics.CheckSphere(spawnPoint.position, config.PirateClearRadius, shipLayers, QueryTriggerInteraction.Collide);
        }
    }
}
