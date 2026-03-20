using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PendulumAnalyzer : MonoBehaviour
{
    // Wyniki analizy
    public float g_exp;         // przyspieszenie ziemskie z regresji
    public float b_exp;         // wyraz wolny
    public float sigma_a;       // niepewność współczynnika kierunkowego
    public float R2;            // współczynnik determinacji

    public List<float> X;       // T²
    public List<float> Y;       // 4π²L

    // ✅ Główna metoda analizy
    public void Analyze(List<float> lengths, List<float[]> periods)
    {
        if (lengths == null || periods == null || lengths.Count == 0)
        {
            Debug.LogError("Brak danych wejściowych do analizy.");
            return;
        }

        X = new List<float>();
        Y = new List<float>();

        float c = 4 * Mathf.PI * Mathf.PI;

        // ---------------------------------------------------------------
        // ✅ 1. Przekształcenie danych do formy:
        //    X = T²
        //    Y = 4π² · L
        // ---------------------------------------------------------------
        for (int i = 0; i < lengths.Count; i++)
        {
            float T_avg = periods[i].Average();
            X.Add(T_avg * T_avg);       // T²
            Y.Add(c * lengths[i]);      // 4π²L
        }

        // ---------------------------------------------------------------
        // ✅ 2. Regresja liniowa: Y = aX + b
        // ---------------------------------------------------------------
        int n = X.Count;
        float sx = X.Sum();
        float sy = Y.Sum();
        float sxy = X.Zip(Y, (x, y) => x * y).Sum();
        float sx2 = X.Sum(v => v * v);

        float denom = Mathf.Max(1e-6f, n * sx2 - sx * sx);

        float a = (n * sxy - sx * sy) / denom;
        float b = (sy - a * sx) / n;

        g_exp = a;      // ✅ współczynnik kierunkowy = g
        b_exp = b;

        // ---------------------------------------------------------------
        // ✅ 3. Niepewności: σₐ
        // ---------------------------------------------------------------
        float SSE = 0f;
        for (int i = 0; i < n; i++)
        {
            float y_hat = a * X[i] + b;
            SSE += (Y[i] - y_hat) * (Y[i] - y_hat);
        }

        float s_e = Mathf.Sqrt(SSE / (n - 2));
        float Sxx = X.Sum(v => (v - sx / n) * (v - sx / n));

        sigma_a = s_e / Mathf.Sqrt(Sxx);      // ✅ Δg = σₐ

        // ---------------------------------------------------------------
        // ✅ 4. Współczynnik determinacji R²
        // ---------------------------------------------------------------
        float y_mean = sy / n;
        float SS_tot = Y.Sum(v => (v - y_mean) * (v - y_mean));

        R2 = 1f - (SSE / SS_tot);

        Debug.Log($"✓ ANALIZA ZAKOŃCZONA: g = {g_exp:F4} ± {sigma_a:F4}, b = {b_exp:F4}, R² = {R2:F4}");
    }
}
