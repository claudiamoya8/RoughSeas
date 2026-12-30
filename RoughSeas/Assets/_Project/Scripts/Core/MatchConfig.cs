using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// When a match ends and how many points it is worth.
    /// </summary>
    [CreateAssetMenu(fileName = "MatchConfig", menuName = "Rough Seas/Match Config")]
    public class MatchConfig : ScriptableObject
    {
        [SerializeField] private int deliveriesToWin = 20;
        [SerializeField] private int sinkingsToLose = 3;

        [Header("Score")]
        [SerializeField] private int pointsPerShip = 100;
        [Tooltip("Points for each second under the time limit. Only if the match is won.")]
        [SerializeField] private int bonusPerSecond = 5;
        [Tooltip("In seconds.")]
        [SerializeField] private float bonusTimeLimit = 360f;

        public int DeliveriesToWin => deliveriesToWin;
        public int SinkingsToLose => sinkingsToLose;
        public int PointsPerShip => pointsPerShip;
        public int BonusPerSecond => bonusPerSecond;
        public float BonusTimeLimit => bonusTimeLimit;
    }
}
