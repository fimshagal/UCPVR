using System.Collections.Generic;

namespace CPVR
{
    public class CollatzResult
    {
        public List<long> Sequence;
        public int Steps;
        public StoppedBecause StoppedBecause;
        public List<long> DetectedCycle;
        public AdicDebug Adic;
    }
}
