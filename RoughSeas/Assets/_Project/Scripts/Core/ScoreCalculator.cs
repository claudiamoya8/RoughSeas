using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// The score formula: points for each delivery and, if the match is won, a bonus for being fast.
    /// </summary>
    public static class ScoreCalculator
    {
        public static int Calculate(int deliveries, float time, bool won, MatchConfig config)
        {
            int score = deliveries * config.PointsPerShip;

            if (won && time < config.BonusTimeLimit)
            {
                // Rounded up so that the bonus matches the whole seconds of the clock on the screen.
                int secondsLeft = Mathf.CeilToInt(config.BonusTimeLimit - time);
                score += secondsLeft * config.BonusPerSecond;
            }

            return score;
        }
    }
}
