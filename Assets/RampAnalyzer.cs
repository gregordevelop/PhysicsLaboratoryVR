using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RampAnalyzer : MonoBehaviour
{
    [Serializable]
    public class RampResult
    {
        public float[] accelerations;     // a_i [m/s²]
        public float meanAcceleration;    // średnia ā
        public float[] sigmaA;            // niepewność przyspieszeń (Δa)
        public float[] times;             // czasy od startu (t_i)
        public float[] distances;         // odległości od startu (s_i)
    }

    /// <summary>
    /// Analiza danych z równi pochyłej – wariant "od początku".
    /// Każdy punkt ma własną odległość s_i i czas t_i liczony od startu.
    /// Dla każdego punktu liczymy: a_i = 2 * s_i / t_i².
    /// Niepewność Δa obliczana z propagacji błędu: (Δa / a) ≈ 2 * (Δt / t).
    /// </summary>
    public static RampResult AnalyzeFromStart(List<float> distances, List<float[]> timeSeries)
    {
        if (distances == null || timeSeries == null || distances.Count != timeSeries.Count)
        {
            Debug.LogError("❌ Dane wejściowe niepoprawne – liczba czasów i odległości się nie zgadza!");
            return null;
        }

        int n = distances.Count;
        float[] aVals = new float[n];
        float[] sigmaA = new float[n];
        float[] meanTimes = new float[n];

        for (int i = 0; i < n; i++)
        {
            float s = distances[i];        // odległość od startu (np. 0.72, 1.44, 2.16)
            var tList = timeSeries[i];     // zestaw czasów prób od startu

            if (tList == null || tList.Length == 0)
            {
                aVals[i] = float.NaN;
                sigmaA[i] = float.NaN;
                continue;
            }

            // średni czas i jego odchylenie standardowe
            float tMean = tList.Average();
            meanTimes[i] = tMean;

            float tStd = 0f;
            if (tList.Length > 1)
            {
                float sum2 = 0f;
                foreach (float t in tList)
                    sum2 += Mathf.Pow(t - tMean, 2);
                tStd = Mathf.Sqrt(sum2 / (tList.Length - 1));
            }

            // przyspieszenie od początku
            float a = 2f * s / Mathf.Max(1e-8f, tMean * tMean);
            aVals[i] = a;

            // niepewność przyspieszenia (Δa / a ≈ 2 * Δt / t)
            float relUnc = (tMean > 0f && tStd > 0f) ? 2f * (tStd / tMean) : 0f;
            sigmaA[i] = Mathf.Abs(a) * relUnc;
        }

        // średnia przyspieszenia (pomocniczo do wykresu)
        float meanA = aVals.Where(v => !float.IsNaN(v)).DefaultIfEmpty(0f).Average();

        return new RampResult
        {
            accelerations = aVals,
            meanAcceleration = meanA,
            sigmaA = sigmaA,
            times = meanTimes,
            distances = distances.ToArray()
        };
    }
}
