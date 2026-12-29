using System;
using RoughSeas.Ships;
using RoughSeas.Spawning;
using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// The scoreboard. It listens to every ship and announces when the match is won or lost.
    /// </summary>
    public class MatchStats : MonoBehaviour
    {
        [SerializeField] private ShipFactory factory;
        [SerializeField] private MatchConfig config;

        private bool isOver;

        public int Delivered { get; private set; }
        public int Sunk { get; private set; }
        public float ElapsedTime { get; private set; }

        public event Action<MatchStats> OnChanged;
        public event Action OnVictory;
        public event Action OnDefeat;

        private void OnEnable()
        {
            factory.OnShipSpawned += HandleShipSpawned;
        }

        private void OnDisable()
        {
            factory.OnShipSpawned -= HandleShipSpawned;
        }

        private void Update()
        {
            // Time.timeScale only stops the clock on the next frame, and it would go past the time of the result.
            if (!isOver)
            {
                ElapsedTime += Time.deltaTime;
            }
        }

        public MatchResult BuildResult(bool won)
        {
            int score = ScoreCalculator.Calculate(Delivered, ElapsedTime, won, config);
            return new MatchResult(won, Delivered, Sunk, ElapsedTime, score);
        }

        private void HandleShipSpawned(MerchantShip ship)
        {
            ship.OnDelivered += HandleShipDelivered;
            ship.OnSunk += HandleShipSunk;
        }

        private void HandleShipDelivered(MerchantShip ship)
        {
            Unsubscribe(ship);

            if (isOver)
            {
                return;
            }

            Delivered++;
            OnChanged?.Invoke(this);

            if (Delivered >= config.DeliveriesToWin)
            {
                isOver = true;
                OnVictory?.Invoke();
            }
        }

        private void HandleShipSunk(MerchantShip ship, SinkCause cause)
        {
            Unsubscribe(ship);

            // When two ships crash, the first one may end the match before the second one arrives here.
            if (isOver)
            {
                return;
            }

            Sunk++;
            OnChanged?.Invoke(this);

            if (Sunk >= config.SinkingsToLose)
            {
                isOver = true;
                OnDefeat?.Invoke();
            }
        }

        // The ship will be reused, and it would be counted twice if we kept listening to it.
        private void Unsubscribe(MerchantShip ship)
        {
            ship.OnDelivered -= HandleShipDelivered;
            ship.OnSunk -= HandleShipSunk;
        }
    }
}
