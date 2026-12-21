using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Centrifuge
{
    public class OperatorUI : MonoBehaviour
    {
        [Header("Ссылки")] public CentrifugeSystem system;
        public TrendRecorder trends;

        [Header("UI")] public Text statusTable;
        public Text selectedInfo;
        public Text sludgePanel;
        public Slider sludgeDensity;
        public Slider sludgeSolids;
        public Slider sludgeFlocculant;
        public Slider foulingRate;
        public Button washButton;
        public Dropdown selectedDropdown;
        public RawImage trendImage; // простейший график
        public int selectedIndex = 0;

        [Header("Тренд")] public string trendSeriesName = "Centrifuge_1_IT";
        public int trendPoints = 200;

        private Texture2D trendTex;

        void Start()
        {
            if (system == null) system = FindObjectOfType<CentrifugeSystem>();
            if (trends == null) trends = FindObjectOfType<TrendRecorder>();

            // Симулятор
            var sim = system != null ? system.simulator : null;
            if (sim != null)
            {
                sludgeDensity.onValueChanged.AddListener(v => sim.sludge.densityFactor = v);
                sludgeSolids.onValueChanged.AddListener(v => sim.sludge.solidsFactor = v);
                sludgeFlocculant.onValueChanged.AddListener(v => sim.sludge.flocculantFactor = v);
                foulingRate.onValueChanged.AddListener(v => sim.sludge.foulingRate = v * 0.01f);

                sludgeDensity.value = sim.sludge.densityFactor;
                sludgeSolids.value = sim.sludge.solidsFactor;
                sludgeFlocculant.value = sim.sludge.flocculantFactor;
                foulingRate.value = sim.sludge.foulingRate * 100f;
            }

            // Выбор центрифуги
            selectedDropdown.ClearOptions();
            var opts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < system.configs.Count; i++)
                opts.Add(system.configs[i].name);
            selectedDropdown.AddOptions(opts);
            selectedDropdown.onValueChanged.AddListener(idx => selectedIndex = idx);

            // Кнопка промывки
            if (washButton != null)
                washButton.onClick.AddListener(() => system.FinishWash(selectedIndex));

            // Текстура для графика
            if (trendImage != null)
            {
                trendTex = new Texture2D(512, 200, TextureFormat.RGBA32, false);
                trendImage.texture = trendTex;
            }
        }

        void Update()
        {
            UpdateStatusTable();
            UpdateSelectedInfo();
            UpdateSludgePanel();
            UpdateTrend();
        }

        private void UpdateStatusTable()
        {
            if (statusTable == null || system == null) return;
            var sb = new StringBuilder();
            sb.AppendLine("№  Имя           Момент  I_T   I_Foul  Время  Статус");
            sb.AppendLine("---------------------------------------------------------");
            for (int i = 0; i < system.configs.Count; i++)
            {
                var c = system.configs[i];
                var o = system.outputs[i];
                sb.AppendLine(
                    $"{i + 1,2}  {c.name,-13} {c.torque,5:F1}  {o.iT,4:F2}  {o.iFoul,5:F2}  {c.timeSinceWash,5:F0}  {o.diagnosis}");
            }

            statusTable.text = sb.ToString();
        }

        private void UpdateSelectedInfo()
        {
            if (selectedInfo == null || system == null) return;
            if (selectedIndex < 0 || selectedIndex >= system.configs.Count) return;

            var c = system.configs[selectedIndex];
            var o = system.outputs[selectedIndex];

            var sb = new StringBuilder();
            sb.AppendLine($"=== {c.name} ===");
            sb.AppendLine($"Moment: {c.torque:F1}   Current: {c.current:F1}   Valve: {c.valveOpen:F1}%");
            sb.AppendLine($"I_T={o.iT:F2}  I_A={o.iA:F2}  I_time={o.iTime:F2}  I_foul={o.iFoul:F2}");
            sb.AppendLine($"Threshold: {o.threshold:F2}   TrendUp: {(o.iTFiltered > o.iTPrev ? "yes" : "no")}");
            sb.AppendLine($"Diagnosis: {o.diagnosis}");
            selectedInfo.text = sb.ToString();
        }

        private void UpdateSludgePanel()
        {
            if (sludgePanel == null || system == null || system.simulator == null) return;
            var s = system.simulator.sludge;
            sludgePanel.text =
                $"Sludge: ρ={s.densityFactor:F2}  solids={s.solidsFactor:F2}  floc={s.flocculantFactor:F2}  foul={s.foulingRate * 100:F2}%/min";
        }

        private void UpdateTrend()
        {
            if (trendTex == null || trends == null) return;

            var series = trends.GetSeries(trendSeriesName);
            if (series == null || series.points.Count < 2) return;

            int n = Mathf.Min(trendPoints, series.points.Count);
            int start = series.points.Count - n;

            float min = float.MaxValue, max = float.MinValue;
            for (int i = start; i < series.points.Count; i++)
            {
                float v = series.points[i].value;
                if (v < min) min = v;
                if (v > max) max = v;
            }

            if (Mathf.Abs(max - min) < 1e-6f) max = min + 1f;

            int w = trendTex.width, h = trendTex.height;
            Color[] pixels = new Color[w * h];

            // Фон
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(0.08f, 0.08f, 0.1f, 1f);

            // Оси
            for (int y = 0; y < h; y += h / 4)
            for (int x = 0; x < w; x++)
                pixels[y * w + x] = new Color(0.2f, 0.2f, 0.2f, 1f);

            // Линия
            for (int i = 1; i < n; i++)
            {
                float v0 = series.points[start + i - 1].value;
                float v1 = series.points[start + i].value;
                float x0 = (float)(i - 1) / (n - 1) * (w - 1);
                float x1 = (float)i / (n - 1) * (w - 1);
                float y0 = (v0 - min) / (max - min) * (h - 1);
                float y1 = (v1 - min) / (max - min) * (h - 1);

                DrawLine(pixels, w, h, (int)x0, (int)y0, (int)x1, (int)y1, Color.green);
            }

            trendTex.SetPixels(pixels);
            trendTex.Apply();
        }

        private void DrawLine(Color[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
        {
            int dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x0 >= 0 && x0 < w && y0 >= 0 && y0 < h)
                    px[y0 * w + x0] = c;
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }
    }
}