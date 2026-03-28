using UnityEngine;

namespace CPVR {
    public class Renderer : MonoBehaviour
    {
        void Start()
        {
            var result = Collatz.GenerateSequenceAdic(27);

            Debug.Log($"Start: 27 | Steps: {result.Steps} | Stopped: {result.StoppedBecause}");
            Debug.Log($"Sequence length: {result.Sequence.Count}");
            Debug.Log($"Sequence: {string.Join(" → ", result.Sequence)}");

            if (result.DetectedCycle != null)
                Debug.Log($"Cycle: {string.Join(" → ", result.DetectedCycle)}");

            if (result.Adic != null)
            {
                var last = result.Adic.VProfiles[result.Adic.VProfiles.Count - 1];
                Debug.Log($"Last VProfile — v2: {last.V2}, v3: {last.V3}, z3depth: {last.Z3ChainDepth}");
            }
        }
    }    
}

