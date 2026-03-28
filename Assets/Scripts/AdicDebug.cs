using System.Collections.Generic;

namespace CPVR
{
    public class AdicDebug
    {
        public TraceMode Mode;
        public List<int> KProfile;
        public List<VProfile> VProfiles;
        public List<List<long>> Residues;
        public CycleByState? CycleByState;
    }
}
