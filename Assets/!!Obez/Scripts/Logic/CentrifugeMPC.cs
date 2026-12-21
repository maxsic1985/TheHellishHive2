namespace Centrifug
{
    public class CentrifugeMPC
    {
        private const float Alpha = 0.2f;

        public CentrifugeOutput Compute(CentrifugeConfig cfg, CentrifugeOutput prev)
        {
            var outp = new CentrifugeOutput();

            float torqueNorm = NormHelper.NormByValve(cfg.valveOpen, cfg.torqueNormTab);
            float currentNorm = NormHelper.NormByValve(cfg.valveOpen, cfg.currentNormTab);
            if (torqueNorm < 1f) torqueNorm = 1f;
            if (currentNorm < 1f) currentNorm = 1f;

            outp.iT = cfg.torque / torqueNorm;
            outp.iA = cfg.current / currentNorm;

            outp.iTime = cfg.timeNormWash < 1f ? 0f : cfg.timeSinceWash / cfg.timeNormWash;

            float prevFiltered = prev != null ? prev.iTFiltered : outp.iT;
            outp.iTPrev = prevFiltered;
            outp.iTFiltered = Alpha * outp.iT + (1f - Alpha) * prevFiltered;

            outp.iFoul = 0.5f * outp.iT + 0.3f * outp.iA + 0.2f * outp.iTime;

            outp.threshold = cfg.vibration > 5f ? 1.25f : 1.4f;

            outp.recommendWash = false;
            outp.triggerWash = false;

            bool trendUp = outp.iTFiltered > outp.iTPrev;
            if (cfg.running && !cfg.washActive)
            {
                if (outp.iT > 1.6f)
                {
                    outp.triggerWash = true;
                    outp.diagnosis = "Torque critically high";
                }
                else if (outp.iFoul > outp.threshold && trendUp && outp.iTime > 1f)
                {
                    outp.triggerWash = true;
                    outp.diagnosis = "High fouling + rising trend + long runtime";
                }
                else if (outp.iFoul > 1.2f && trendUp && outp.iTime > 1.5f)
                {
                    outp.recommendWash = true;
                    outp.diagnosis = "Moderate fouling + rising trend";
                }
                else if (cfg.vibration > 6f && outp.iT > 1.3f)
                {
                    outp.triggerWash = true;
                    outp.diagnosis = "Vibration + high torque";
                }
                else
                {
                    outp.diagnosis = "Normal";
                }
            }
            else
            {
                outp.diagnosis = cfg.washActive ? "Washing" : "Stopped";
            }

            outp.fault = false;
            if (cfg.torque < 0f || cfg.torque > 150f) outp.fault = true;
            if (cfg.current < 0f || cfg.current > 150f) outp.fault = true;
            if (cfg.valveOpen < 0f || cfg.valveOpen > 105f) outp.fault = true;

            if (outp.fault)
            {
                outp.triggerWash = false;
                outp.recommendWash = false;
                outp.diagnosis = "Sensor fault — decision blocked";
            }

            return outp;
        }
    }
}