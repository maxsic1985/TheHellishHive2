using System.Collections.Generic;
using Centrifug;
using UnityEngine;

namespace Centrifuge
{
    
public class CentrifugeSystem : MonoBehaviour
{
    [Header("Состав")]
    public int count = 8;

    [Header("Симуляция")]
    public float timeStepMinutes = 1f;

    [Header("Состояние")]
    public List<CentrifugeConfig> configs = new List<CentrifugeConfig>();
    public List<CentrifugeOutput> outputs = new List<CentrifugeOutput>();
    private List<CentrifugeOutput> previousOutputs = new List<CentrifugeOutput>();

    [Header("События")]
    public System.Action<int, string> OnWashTriggered;
    public System.Action<string> OnSludgeMessage;

    public CentrifugeSimulator simulator;

    private readonly CentrifugeMPC mpc = new CentrifugeMPC();
    private bool backupBusy = false;
    private int backupIndex = -1;
    private float timer;

    void Start()
    {
        if (simulator == null) simulator = FindObjectOfType<CentrifugeSimulator>();
        InitSystem();
    }

    public void InitSystem()
    {
        configs.Clear();
        outputs.Clear();
        previousOutputs.Clear();

        for (int i = 0; i < count; i++)
        {
            var cfg = new CentrifugeConfig
            {
                name = $"Centrifuge_{i + 1}",
                torque = 40f,
                current = 35f,
                valveOpen = 50f,
                vibration = 2f,
                timeSinceWash = 0f,
                running = true
            };
            cfg.EnsureDefaults();

            configs.Add(cfg);
            outputs.Add(new CentrifugeOutput());
            previousOutputs.Add(new CentrifugeOutput());
        }

        backupIndex = count - 1;
        configs[backupIndex].running = false;
        configs[backupIndex].backupReady = true;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeStepMinutes * 60f)
        {
            timer = 0f;
            Step();
        }
    }

    public void Step()
    {
        // 1. Симуляция входных сигналов
        if (simulator != null)
            simulator.SimulateStep(timeStepMinutes);

        // 2. Расчёт MPC по каждой центрифуге
        for (int i = 0; i < count; i++)
        {
            var outp = mpc.Compute(configs[i], previousOutputs[i]);
            outputs[i] = outp;
            previousOutputs[i] = outp;
            if (configs[i].running && !configs[i].washActive)
                configs[i].timeSinceWash += timeStepMinutes;

            // 3. Автовывод на промывку
            if (outp.triggerWash && !configs[i].washActive)
            {
                if (configs[i].backupReady && !backupBusy && i != backupIndex)
                    TriggerWashWithBackup(i);
                else
                    Debug.LogWarning($"[{configs[i].name}] Wash pending — backup busy");
            }
        }
    }

    private void TriggerWashWithBackup(int index)
    {
        backupBusy = true;

        configs[index].running = false;
        configs[index].washActive = true;

        configs[backupIndex].running = true;
        configs[backupIndex].timeSinceWash = 0f;

        OnWashTriggered?.Invoke(index, configs[index].name);
        Debug.Log($"[System] Wash {configs[index].name}, backup {configs[backupIndex].name}");
    }

    /// <summary>Вызывается из UI при завершении промывки</summary>
    public void FinishWash(int index)
    {
        if (index < 0 || index >= count) return;

        configs[index].washActive = false;
        configs[index].timeSinceWash = 0f;
        configs[index].running = true;

        // Резерв обратно в ожидание
        if (index != backupIndex)
        {
            configs[backupIndex].running = false;
            configs[backupIndex].timeSinceWash = 0f;
            backupBusy = false;
        }
    }
}
}

