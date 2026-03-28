namespace CPVR
{
    public struct GenerationOptions
    {
        public int MaxSteps;
        public TraceMode Mode;
        public bool TrackAdic;
        public int[] ResidueBits;
        public bool StopOnStateCycle;

        public static GenerationOptions Default => new GenerationOptions
        {
            MaxSteps = 200_000,
            Mode = TraceMode.Full,
            TrackAdic = true,
            ResidueBits = new[] { 8, 12, 16 },
            StopOnStateCycle = true
        };
    }
}
