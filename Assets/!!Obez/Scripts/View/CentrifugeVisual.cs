using Centrifug;
using UnityEngine;

namespace Centrifuge
{
    /// <summary>
    /// Визуализация одной центрифуги: вращение, цвет состояния.
    /// Вешается на корневой GameObject каждой центрифуги.
    /// </summary>
    public class CentrifugeVisual : MonoBehaviour
    {
        [Header("Ссылки")] public CentrifugeSystem system;
        public int index; // номер центрифуги (0..7)
        public Transform rotor; // вращающийся барабан
        public Renderer bodyRenderer; // окрашиваемое тело
        public Light statusLight; // сигнальная лампа
        public float rotationSpeed = 90f; // градусов/сек при работе

        [Header("Цвета")] public Color colorNormal = Color.green;
        public Color colorWarning = Color.yellow;
        public Color colorCritical = Color.red;
        public Color colorWash = Color.cyan;
        public Color colorStopped = Color.gray;

        void Start()
        {
            if (system == null) system = FindObjectOfType<CentrifugeSystem>();
            if (rotor == null) rotor = transform;
        }

        void Update()
        {
            if (system == null || index >= system.configs.Count) return;

            var cfg = system.configs[index];
            var outp = system.outputs[index];

            // Вращение
            float speed = cfg.running ? rotationSpeed : 0f;
            if (rotor != null)
                rotor.Rotate(Vector3.up, speed * Time.deltaTime, Space.Self);

            // Цвет
            Color c = PickColor(cfg, outp);
            if (bodyRenderer != null)
                bodyRenderer.material.color = c;
            if (statusLight != null)
                statusLight.color = c;
        }

        private Color PickColor(CentrifugeConfig cfg, CentrifugeOutput outp)
        {
            if (cfg.washActive) return colorWash;
            if (!cfg.running) return colorStopped;
            if (outp.fault) return colorCritical;
            if (outp.triggerWash) return colorCritical;
            if (outp.recommendWash) return colorWarning;
            if (outp.iFoul > 1.2f) return colorWarning;
            return colorNormal;
        }
    }
}