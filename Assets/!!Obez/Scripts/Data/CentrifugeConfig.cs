using System;
using UnityEngine;

namespace Centrifug
{
    [Serializable]
    public class CentrifugeConfig
    {
        public string name = "Centrifuge_1";

        // Входные сигналы (приходят из симулятора или ПЛК)
        public float torque;
        public float current;
        public float valveOpen;
        public float vibration;
        public bool running = true;
        public bool washActive = false;
        public bool backupReady = true;

        // Уставки
        public float[] torqueNormTab = new float[10];
        public float[] currentNormTab = new float[10];
        public float timeNormWash = 120f;
        public float timeSinceWash = 0f;

        public static float[] DefaultTorqueNorm() => new[]
        {
            20f, 30f, 40f, 50f, 60f, 68f, 74f, 80f, 86f, 90f
        };

        public static float[] DefaultCurrentNorm() => new[]
        {
            18f, 26f, 34f, 42f, 50f, 58f, 64f, 70f, 76f, 80f
        };

        public void EnsureDefaults()
        {
            if (torqueNormTab == null || torqueNormTab.Length < 10)
                torqueNormTab = DefaultTorqueNorm();
            if (currentNormTab == null || currentNormTab.Length < 10)
                currentNormTab = DefaultCurrentNorm();
        }
    }
}