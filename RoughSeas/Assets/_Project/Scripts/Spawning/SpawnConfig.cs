using UnityEngine;

namespace RoughSeas.Spawning
{
    /// <summary>
    /// How often ships appear. All the times are in seconds.
    /// </summary>
    [CreateAssetMenu(fileName = "SpawnConfig", menuName = "Rough Seas/Spawn Config")]
    public class SpawnConfig : ScriptableObject
    {
        [SerializeField] private float firstShipDelay = 3f;
        [Tooltip("Time between ships at the start of the match.")]
        [SerializeField] private float firstSpawnInterval = 8f;
        [Tooltip("How much the time between ships drops each time.")]
        [SerializeField] private float intervalDrop = 1f;
        [Tooltip("How often the time between ships drops.")]
        [SerializeField] private float intervalDropPeriod = 30f;
        [SerializeField] private float minSpawnInterval = 3f;

        public float FirstShipDelay => firstShipDelay;
        public float FirstSpawnInterval => firstSpawnInterval;
        public float IntervalDrop => intervalDrop;
        public float IntervalDropPeriod => intervalDropPeriod;
        public float MinSpawnInterval => minSpawnInterval;
    }
}
