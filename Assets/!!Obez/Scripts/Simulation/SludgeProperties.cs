using UnityEngine;

namespace Centrifuge
{
    [System.Serializable]
    public class SludgeProperties
    {
        [Range(0.5f, 2f)] public float densityFactor = 1f; // плотность относительно нормы
        [Range(0.5f, 2f)] public float solidsFactor = 1f; // концентрация сухого вещества
        [Range(0.5f, 2f)] public float flocculantFactor = 1f; // эффективность флокулянта
        [Range(0f, 1f)] public float foulingRate = 0.002f; // скорость загрязнения (доля/мин)

        [Header("Шум")] [Range(0f, 0.2f)] public float torqueNoise = 0.025f;
        [Range(0f, 0.2f)] public float currentNoise = 0.025f;
        [Range(0f, 1f)] public float vibrationNoise = 0.3f;
    }
}