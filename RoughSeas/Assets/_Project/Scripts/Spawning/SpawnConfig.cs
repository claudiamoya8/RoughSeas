using RoughSeas.Common;
using RoughSeas.Pirates;
using UnityEngine;

namespace RoughSeas.Spawning
{
    /// <summary>
    /// When the merchant ships and the pirate appear. All the times are in seconds.
    /// </summary>
    [CreateAssetMenu(fileName = "SpawnConfig", menuName = "Rough Seas/Spawn Config")]
    public class SpawnConfig : ScriptableObject
    {
        [Header("Merchant ships")]
        [SerializeField] private float firstShipDelay = 3f;
        [Tooltip("Time between ships at the start of the match.")]
        [SerializeField] private float firstSpawnInterval = 8f;
        [Tooltip("How much the time between ships drops each time.")]
        [SerializeField] private float intervalDrop = 1f;
        [Tooltip("How often the time between ships drops.")]
        [SerializeField] private float intervalDropPeriod = 30f;
        [SerializeField] private float minSpawnInterval = 3f;

        [Header("Pirate")]
        [SerializeField] private float pirateArrivalTime = 30f;
        [Tooltip("The pirate waits while there is a ship closer than this to the place where it appears.")]
        [SerializeField] private float pirateClearRadius = 4f;
        [SerializeField] private PirateShip easyPirate;
        [SerializeField] private PirateShip hardPirate;

        public float FirstShipDelay => firstShipDelay;
        public float FirstSpawnInterval => firstSpawnInterval;
        public float IntervalDrop => intervalDrop;
        public float IntervalDropPeriod => intervalDropPeriod;
        public float MinSpawnInterval => minSpawnInterval;
        public float PirateArrivalTime => pirateArrivalTime;
        public float PirateClearRadius => pirateClearRadius;

        public PirateShip GetPiratePrefab(Difficulty difficulty)
        {
            return difficulty == Difficulty.Easy ? easyPirate : hardPirate;
        }
    }
}
