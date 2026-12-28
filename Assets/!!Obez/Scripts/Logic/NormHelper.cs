using UnityEngine;

namespace Centrifug
{
    public static class NormHelper
    {
        public static float NormByValve(float valve, float[] tab)
        {
            if (tab == null || tab.Length < 10) return 1f;
            valve = Mathf.Clamp(valve, 0f, 100f);

            int bin = Mathf.FloorToInt(valve / 10f);
            if (bin < 0) bin = 0;
            if (bin > 9) bin = 9;
            if (bin >= 9) return tab[9];

            float low = tab[bin];
            float high = tab[bin + 1];
            float centerLow = bin * 10f + 5f;
            float frac = (valve - centerLow) / 10f;
            return low + frac * (high - low);
        }
    }
}