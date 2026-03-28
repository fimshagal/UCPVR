namespace CPVR
{
    public struct CollatzParams
    {
        public int Divisor;
        public int Multiplier;
        public int Increment;

        public static CollatzParams Default => new CollatzParams
        {
            Divisor = 2,
            Multiplier = 3,
            Increment = 1
        };
    }
}
