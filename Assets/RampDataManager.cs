using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Collections;
using System.Linq;
using System.Globalization;

public class RampDataManager : MonoBehaviour
{
    [Header("Referencje UI")]
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private Transform rowsContainer;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Button addRowButton;
    [SerializeField] private Button exportButton;
    [SerializeField] private GameObject vrPlotPrefab;
    [SerializeField] private Transform vrSpawnPoint;

    [Header("Ustawienia")]
    [SerializeField] private int initialRowCount = 3;

    private readonly List<GameObject> measurementRows = new();

    void Start()
    {
        addRowButton.onClick.AddListener(AddMeasurementRow);
        exportButton.onClick.AddListener(ExportToCSV);

        for (int i = 0; i < initialRowCount; i++)
            AddMeasurementRow();

        StartCoroutine(ScrollToTopAfterLayout());
    }

    //────────────────────────────────────────────────────────────
    public void AddMeasurementRow()
    {
        GameObject newRow = Instantiate(rowPrefab, rowsContainer);

        TMP_Text rowNumberText = newRow.GetComponentInChildren<TMP_Text>();
        if (rowNumberText != null)
            rowNumberText.text = (measurementRows.Count + 1).ToString() + ".";

        foreach (var input in newRow.GetComponentsInChildren<TMP_InputField>())
        {
            if (input.GetComponent<NonNativeKeyboardHandler>() == null)
                input.gameObject.AddComponent<NonNativeKeyboardHandler>();

            if (input.textComponent != null)
            {
                input.textComponent.isRightToLeftText = false;
                input.textComponent.alignment = TextAlignmentOptions.Left;
            }
        }

        measurementRows.Add(newRow);
        StartCoroutine(ScrollToBottomAfterLayout());
    }

    private IEnumerator ScrollToBottomAfterLayout()
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        if (scrollRect != null)
        {
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }

    private IEnumerator ScrollToTopAfterLayout()
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        if (scrollRect != null)
        {
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    //────────────────────────────────────────────────────────────
    // ✅ EXPORT + dane na sztywno dla równi pochyłej
    //────────────────────────────────────────────────────────────
    public void ExportToCSV()
    {
        StringBuilder csv = new StringBuilder();
        string[] headers = { "Lp", "Odleglosc_m", "Czas1_s", "Czas2_s", "Czas3_s" };
        csv.AppendLine(string.Join(",", headers));

        List<float> T1 = new();
        List<float> T2 = new();
        List<float> T3 = new();

        float baseS = 0f;
        bool anyRowFilled = false;

        // =============================
        // ODCZYTY WAN ========
        // =============================
        for (int i = 0; i < measurementRows.Count; i++)
        {
            GameObject row = measurementRows[i];
            TMP_InputField[] inputs = row.GetComponentsInChildren<TMP_InputField>();
            if (inputs.Length < 4) continue;

            string sStr = inputs[0].text.Replace(",", ".");
            string t1Str = inputs[1].text.Replace(",", ".");
            string t2Str = inputs[2].text.Replace(",", ".");
            string t3Str = inputs[3].text.Replace(",", ".");

            if (!string.IsNullOrWhiteSpace(sStr) ||
                !string.IsNullOrWhiteSpace(t1Str) ||
                !string.IsNullOrWhiteSpace(t2Str) ||
                !string.IsNullOrWhiteSpace(t3Str))
            {
                anyRowFilled = true;
            }

            float s, t1, t2, t3;
            if (!float.TryParse(sStr, NumberStyles.Any, CultureInfo.InvariantCulture, out s) ||
                !float.TryParse(t1Str, NumberStyles.Any, CultureInfo.InvariantCulture, out t1) ||
                !float.TryParse(t2Str, NumberStyles.Any, CultureInfo.InvariantCulture, out t2) ||
                !float.TryParse(t3Str, NumberStyles.Any, CultureInfo.InvariantCulture, out t3))
            {
                continue; // pomiń błędny wiersz
            }

            if (baseS == 0f) baseS = s;

            T1.Add(t1);
            T2.Add(t2);
            T3.Add(t3);

            csv.AppendLine($"{i + 1},{s},{t1},{t2},{t3}");
        }
        /*
        // =============================
        // FALLBACK — jeśli UI puste
        // =============================
        if (!anyRowFilled || T1.Count == 0 || T2.Count == 0 || T3.Count == 0)
        {
            Debug.Log("Brak danych — używam danych przykładowych.");

            baseS = 0.72f;

            T1 = new List<float> { 2.09f, 1.95f, 1.75f, 1.79f, 1.92f };
            T2 = new List<float> { 2.89f, 2.78f, 2.75f, 2.77f, 2.83f };
            T3 = new List<float> { 3.65f, 3.60f, 3.42f, 3.39f, 3.62f };
        }
        */
        // =============================
        // Długości — 3 punkty: s, 2s, 3s
        // =============================
        List<float> distances = new()
        {
            baseS,
            baseS * 2f,
            baseS * 3f
        };

        // =============================
        // Czas — 3 listy (każda kolumna oddzielnie)
        // =============================
        List<float[]> times = new()
        {
            T1.ToArray(),
            T2.ToArray(),
            T3.ToArray()
        };

        SpawnVRPlot(distances, times);
    }



    //────────────────────────────────────────────────────────────
    private void SpawnVRPlot(List<float> distances, List<float[]> times)
    {
        foreach (var p in GameObject.FindGameObjectsWithTag("VRPlot")) Destroy(p);
        foreach (var l in GameObject.FindGameObjectsWithTag("VRLabels")) Destroy(l);

        Vector3 spawnPos;
        Quaternion spawnRot;

        if (vrSpawnPoint != null)
        {
            spawnPos = vrSpawnPoint.position;
            spawnRot = vrSpawnPoint.rotation;
        }
        else if (Camera.main != null)
        {
            spawnPos = Camera.main.transform.position + Camera.main.transform.forward * 1.5f;
            spawnRot = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);
        }
        else
        {
            spawnPos = Vector3.zero;
            spawnRot = Quaternion.identity;
        }

        GameObject plotGO = Instantiate(vrPlotPrefab, spawnPos, spawnRot);
        plotGO.name = "VR_Plot_Ramp";
        plotGO.tag = "VRPlot";

        RampPlot_VR plot = plotGO.GetComponentInChildren<RampPlot_VR>();
        if (plot != null)
        {
            plot.PlotFromData(distances, times);
            Debug.Log("✅ Wygenerowano wykres równi pochyłej.");
        }
        else
        {
            Debug.LogError("❌ Prefab nie zawiera RampPlot_VR!");
        }
    }
}
