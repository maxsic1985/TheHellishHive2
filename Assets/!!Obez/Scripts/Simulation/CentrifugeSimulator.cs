using System.Collections.Generic;
using Centrifug;
using UnityEngine;

namespace Centrifuge
{
    /// <summary>
    /// Отдельный класс симуляции: генерирует входные сигналы центрифуг.
    /// В реальном проекте заменяется на OPC UA / Modbus клиент.
    /// </summary>
    public class CentrifugeSimulator : MonoBehaviour
    {
        [Header("Ссылки")] public CentrifugeSystem system;

        [Header("Свойства шлама")] public SludgeProperties sludge = new SludgeProperties();

        [Header("Симуляция")] public float timeStepMinutes = 1f;

        [Header("Случайные изменения свойств шлама")]
        public bool randomSludgeDrift = true;

        public float driftIntervalMinutes = 60f;
        public float driftMagnitude = 0.05f;

        private float driftTimer;
        private float simTime;

        void Start()
        {
            if (system == null) system = FindObjectOfType<CentrifugeSystem>();
        }

        public void SimulateStep(float dtMinutes)
        {
            if (system == null) return;
            simTime += dtMinutes;

            // Периодические «сюрпризы» свойств шлама
            if (randomSludgeDrift)
            {
                driftTimer += dtMinutes;
                if (driftTimer >= driftIntervalMinutes)
                {
                    driftTimer = 0f;
                    ApplyRandomDrift();
                }
            }

            for (int i = 0; i < system.configs.Count; i++)
            {
                SimulateOne(system.configs[i], simTime);
            }
        }

        private void ApplyRandomDrift()
        {
            sludge.densityFactor = Mathf.Clamp(sludge.densityFactor + Random.Range(-driftMagnitude, driftMagnitude),
                0.5f, 2f);
            sludge.solidsFactor =
                Mathf.Clamp(sludge.solidsFactor + Random.Range(-driftMagnitude, driftMagnitude), 0.5f, 2f);
            sludge.flocculantFactor =
                Mathf.Clamp(sludge.flocculantFactor + Random.Range(-driftMagnitude, driftMagnitude), 0.5f, 2f);

            Debug.Log($"[Simulator] Sludge drift: ρ={sludge.densityFactor:F2} " +
                      $"сух={sludge.solidsFactor:F2} флок={sludge.flocculantFactor:F2}");
        }

        private void SimulateOne(CentrifugeConfig cfg, float t)
        {
            if (!cfg.running)
            {
                cfg.torque = 0f;
                cfg.current = 0f;
                cfg.vibration = 0f;
                return;
            }

            float baseTorque = NormHelper.NormByValve(cfg.valveOpen, cfg.torqueNormTab);
            float baseCurrent = NormHelper.NormByValve(cfg.valveOpen, cfg.currentNormTab);

            // Влияние свойств шлама
            float sludgeLoad = sludge.densityFactor * sludge.solidsFactor;
            float flocEffect = 1f / Mathf.Max(0.3f, sludge.flocculantFactor); // хуже флок → больше момент

            // Загрязнение накапливается
            float fouling = 1f + cfg.timeSinceWash * sludge.foulingRate;

            // Шум
            float noiseT = (Mathf.PerlinNoise(t * 0.1f, cfg.valveOpen) * 2f - 1f) * sludge.torqueNoise;
            float noiseA = (Mathf.PerlinNoise(t * 0.13f + 100f, cfg.valveOpen) * 2f - 1f) * sludge.currentNoise;
            float noiseV = (Mathf.PerlinNoise(t * 0.07f + 200f, cfg.valveOpen) * 2f - 1f) * sludge.vibrationNoise;

            cfg.torque = baseTorque * fouling * flocEffect * (1f + noiseT) * sludgeLoad;
            cfg.current = baseCurrent * fouling * flocEffect * (1f + noiseA) * sludgeLoad;
            cfg.vibration = 2f + cfg.timeSinceWash * 0.01f + noiseV;
        }
    }
}