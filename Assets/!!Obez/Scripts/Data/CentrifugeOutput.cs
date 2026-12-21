using System;

namespace Centrifug
{
    [Serializable]
    public class CentrifugeOutput
    {
        public float iT;
        public float iA;
        public float iTime;
        public float iFoul;
        public float iTFiltered;
        public float iTPrev;
        public float threshold;
        public bool recommendWash;
        public bool triggerWash;
        public bool fault;
        public string diagnosis = "Normal";
    }
}