namespace RoughSeas.Core
{
    /// <summary>
    /// How a match ended.
    /// </summary>
    public readonly struct MatchResult
    {
        public bool Won { get; }
        public int Deliveries { get; }
        public int Sinkings { get; }
        public float Time { get; }
        public int Score { get; }

        public MatchResult(bool won, int deliveries, int sinkings, float time, int score)
        {
            Won = won;
            Deliveries = deliveries;
            Sinkings = sinkings;
            Time = time;
            Score = score;
        }
    }
}
