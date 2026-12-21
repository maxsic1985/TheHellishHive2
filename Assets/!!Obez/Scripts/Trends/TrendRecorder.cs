using System.Collections.Generic;
using UnityEngine;

namespace Centrifuge
{
    [System.Serializable]
    public class TrendPoint
    {
        public float time; // секунды симуляции
        public float value;
    }

    [System.Serializable]
    public class TrendSeries
    {
        public string name;
        public List<TrendPoint> points = new List<TrendPoint>();
    }

    /// <summary>
    /// Хранит временные ряды для трендов. В реальном проекте — запись в CSV / БД.
    /// </summary>
    public class TrendRecorder : MonoBehaviour
    {
        [Header("Ссылки")] public CentrifugeSystem system;

        [Header("Настройки")] public float maxPointsPerSeries = 2000;
        public bool recordEveryStep = true;

        [Header("Данные")] public List<TrendSeries> series = new List<TrendSeries>();

        private float simTime;
        private Dictionary<string, TrendSeries> lookup = new Dictionary<string, TrendSeries>();

        void Start()
        {
            if (system == null) system = FindObjectOfType<CentrifugeSystem>();
            if (system != null)
                system.OnWashTriggered += OnWash;
            InitSeries();
        }

        private void InitSeries()
        {
            if (system == null) return;

            foreach (var cfg in system.configs)
            {
                AddSeries($"{cfg.name}_Torque");
                AddSeries($"{cfg.name}_Current");
                AddSeries($"{cfg.name}_Vibration");
                AddSeries($"{cfg.name}_IT");
                AddSeries($"{cfg.name}_IFoul");
            }

            AddSeries("Sludge_Density");
            AddSeries("Sludge_Solids");
            AddSeries("Sludge_Flocculant");
        }

        private void AddSeries(string name)
        {
            var s = new TrendSeries { name = name };
            series.Add(s);
            lookup[name] = s;
        }

        public void RecordStep(float dtMinutes)
        {
            simTime += dtMinutes;
            if (system == null) return;

            for (int i = 0; i < system.configs.Count; i++)
            {
                var cfg = system.configs[i];
                var outp = system.outputs[i];

                Push($"{cfg.name}_Torque", cfg.torque);
                Push($"{cfg.name}_Current", cfg.current);
                Push($"{cfg.name}_Vibration", cfg.vibration);
                Push($"{cfg.name}_IT", outp.iT);
                Push($"{cfg.name}_IFoul", outp.iFoul);
            }

            if (system.simulator != null)
            {
                Push("Sludge_Density", system.simulator.sludge.densityFactor);
                Push("Sludge_Solids", system.simulator.sludge.solidsFactor);
                Push("Sludge_Flocculant", system.simulator.sludge.flocculantFactor);
            }
        }

        private void Push(string name, float value)
        {
            if (!lookup.TryGetValue(name, out var s)) return;
            s.points.Add(new TrendPoint { time = simTime, value = value });
            while (s.points.Count > maxPointsPerSeries)
                s.points.RemoveAt(0);
        }

        private void OnWash(int index, string name)
        {
            Debug.Log($"[Trend] Wash event: {name} at t={simTime:F0} мин");
        }

        public TrendSeries GetSeries(string name)
        {
            lookup.TryGetValue(name, out var s);
            return s;
        }
    }
}