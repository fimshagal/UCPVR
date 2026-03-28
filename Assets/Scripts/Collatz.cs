using System;
using System.Collections.Generic;

namespace CPVR
{
    public static class Collatz
    {
        private static int V2(long x)
        {
            int k = 0;
            while ((x & 1) == 0)
            {
                x >>= 1;
                k++;
            }
            return k;
        }

        private static int V3(long x)
        {
            int k = 0;
            while (x % 3 == 0)
            {
                x /= 3;
                k++;
            }
            return k;
        }

        private static int Z3ChainDepth(long n)
        {
            long current = n;
            int count = 0;

            while (current > 1 && (current - 1) % 3 == 0)
            {
                long next = (current - 1) / 3;
                if (next < 1) break;
                current = next;
                count++;
            }

            return count;
        }

        private static long StepFull(long n, int d, int q, int t)
        {
            return n % d == 0 ? n / d : (long)q * n + t;
        }

        private static (long nextOdd, int k) StepOddOnly(long nOdd, int q, int t)
        {
            long a;
            try
            {
                a = checked((long)q * nOdd + t);
            }
            catch (OverflowException)
            {
                return (0, 0);
            }

            if (a <= 0) return (a, 0);

            int k = V2(a);
            return (a >> k, k);
        }

        private static CycleByState? DetectCycle(
            Dictionary<string, int> seen, string key, int index)
        {
            if (seen.TryGetValue(key, out int prev))
            {
                return new CycleByState
                {
                    StartIndex = prev,
                    Length = index - prev,
                    StateKey = key
                };
            }

            seen[key] = index;
            return null;
        }

        public static CollatzResult GenerateSequenceAdic(
            long startValue,
            CollatzParams? collatzParams = null,
            GenerationOptions? generationOptions = null)
        {
            var cp = collatzParams ?? CollatzParams.Default;
            var opts = generationOptions ?? GenerationOptions.Default;

            int d = cp.Divisor;
            int q = cp.Multiplier;
            int t = cp.Increment;
            int maxSteps = opts.MaxSteps;
            TraceMode mode = opts.Mode;
            bool trackAdic = opts.TrackAdic;
            int[] residueBits = opts.ResidueBits;
            bool stopOnStateCycle = opts.StopOnStateCycle;

            if (startValue <= 0)
            {
                return new CollatzResult
                {
                    Sequence = new List<long> { startValue },
                    Steps = 0,
                    StoppedBecause = StoppedBecause.NonFiniteOrNegative,
                    DetectedCycle = null
                };
            }

            var seq = new List<long> { startValue };
            var kProfile = new List<int>();

            List<List<long>> residues = null;
            if (trackAdic)
            {
                residues = new List<List<long>>(residueBits.Length);
                for (int i = 0; i < residueBits.Length; i++)
                    residues.Add(new List<long>());
            }

            var vProfiles = new List<VProfile>();
            var seen = new Dictionary<string, int>();

            string MakeResidueKey(long n)
            {
                var parts = new string[residueBits.Length];
                for (int i = 0; i < residueBits.Length; i++)
                {
                    long mod = 1L << residueBits[i];
                    parts[i] = ((n % mod + mod) % mod).ToString();
                }
                return string.Join("|", parts);
            }

            void PushResidues(long n)
            {
                if (residues == null) return;
                for (int i = 0; i < residueBits.Length; i++)
                {
                    long mod = 1L << residueBits[i];
                    residues[i].Add(n % mod);
                }
            }

            void PushValuations(long n)
            {
                if (!trackAdic) return;
                vProfiles.Add(GetVProfile(n));
            }

            CycleByState? cycleByState = null;
            long current = startValue;

            AdicDebug MakeAdic() => trackAdic
                ? new AdicDebug
                {
                    Mode = mode,
                    KProfile = kProfile,
                    Residues = residues,
                    CycleByState = cycleByState,
                    VProfiles = vProfiles
                }
                : null;

            if (mode == TraceMode.OddOnly)
            {
                while (current % 2 == 0) current /= 2;
                seq[0] = current;
            }

            PushResidues(seq[0]);
            PushValuations(seq[0]);

            if (stopOnStateCycle)
            {
                string key = mode == TraceMode.OddOnly
                    ? $"odd:{current}"
                    : $"n:{current}|r:{MakeResidueKey(current)}";
                seen[key] = 0;
            }

            for (int steps = 0; steps < maxSteps; steps++)
            {
                long next;

                if (mode == TraceMode.Full)
                {
                    next = StepFull(current, d, q, t);
                }
                else
                {
                    var (nextOdd, k) = StepOddOnly(current, q, t);
                    kProfile.Add(k);
                    next = nextOdd;
                }

                if (next <= 0)
                {
                    return new CollatzResult
                    {
                        Sequence = seq,
                        Steps = steps,
                        StoppedBecause = StoppedBecause.NonFiniteOrNegative,
                        DetectedCycle = null,
                        Adic = MakeAdic()
                    };
                }

                current = next;
                seq.Add(current);
                PushResidues(current);
                PushValuations(current);

                if (stopOnStateCycle)
                {
                    string key = mode == TraceMode.OddOnly
                        ? $"odd:{current}"
                        : $"n:{current}|r:{MakeResidueKey(current)}";

                    CycleByState? cyc = DetectCycle(seen, key, seq.Count - 1);
                    if (cyc.HasValue)
                    {
                        cycleByState = cyc;
                        var detectedCycle = seq.GetRange(
                            cyc.Value.StartIndex,
                            seq.Count - cyc.Value.StartIndex);

                        return new CollatzResult
                        {
                            Sequence = seq,
                            Steps = steps + 1,
                            StoppedBecause = StoppedBecause.CycleDetected,
                            DetectedCycle = detectedCycle,
                            Adic = MakeAdic()
                        };
                    }
                }
            }

            return new CollatzResult
            {
                Sequence = seq,
                Steps = maxSteps,
                StoppedBecause = StoppedBecause.MaxStepsReached,
                DetectedCycle = null,
                Adic = MakeAdic()
            };
        }

        public static VProfile GetVProfile(long n)
        {
            return new VProfile
            {
                V2 = V2(n),
                V3 = V3(n),
                Z3ChainDepth = Z3ChainDepth(n)
            };
        }
    }
}
