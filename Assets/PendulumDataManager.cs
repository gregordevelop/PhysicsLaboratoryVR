using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Collections;
using System.Globalization;


public class PendulumDataManager : MonoBehaviour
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
    [SerializeField] private int initialRowCount = 5;

    private readonly List<GameObject> measurementRows = new();

    void Start()
    {
        addRowButton.onClick.AddListener(AddMeasurementRow);
        exportButton.onClick.AddListener(ExportToCSV);

        for (int i = 0; i < initialRowCount; i++)
            AddMeasurementRow();

        StartCoroutine(ScrollToTopAfterLayout());
    }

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
    public void ExportToCSV()
    {
        StringBuilder csv = new StringBuilder();
        string[] headers = { "Lp", "Dlugosc_nici_m", "Czas1_s", "Czas2_s", "Czas3_s", "Okres" };
        csv.AppendLine(string.Join(",", headers));

        var lengths = new List<float>();
        var times = new List<float[]>();
        bool anyUserData = false;

        for (int i = 0; i < measurementRows.Count; i++)
        {
            GameObject row = measurementRows[i];

            TMP_InputField lengthInput = row.transform.Find("InputField_Length").GetComponent<TMP_InputField>();
            TMP_InputField t1Input = row.transform.Find("InputField_Time1").GetComponent<TMP_InputField>();
            TMP_InputField t2Input = row.transform.Find("InputField_Time2").GetComponent<TMP_InputField>();
            TMP_InputField t3Input = row.transform.Find("InputField_Time3").GetComponent<TMP_InputField>();
            TMP_InputField nInput = row.transform.Find("InputField_Period").GetComponent<TMP_InputField>();

            string length = lengthInput.text.Trim().Replace(",", ".");
            string time1 = t1Input.text.Trim().Replace(",", ".");
            string time2 = t2Input.text.Trim().Replace(",", ".");
            string time3 = t3Input.text.Trim().Replace(",", ".");
            string periods = nInput.text.Trim().Replace(",", ".");

            if (!string.IsNullOrWhiteSpace(length) ||
                !string.IsNullOrWhiteSpace(time1) ||
                !string.IsNullOrWhiteSpace(time2) ||
                !string.IsNullOrWhiteSpace(time3))
            {
                anyUserData = true;
            }

            // --- DEKLARACJE + PARSOWANIE KROK PO KROKU ---
            float L = 0f, t1 = 0f, t2 = 0f, t3 = 0f, n = 0f;
            bool ok = true;

            if (!float.TryParse(length, NumberStyles.Any, CultureInfo.InvariantCulture, out L)) ok = false;
            if (!float.TryParse(time1, NumberStyles.Any, CultureInfo.InvariantCulture, out t1)) ok = false;
            if (!float.TryParse(time2, NumberStyles.Any, CultureInfo.InvariantCulture, out t2)) ok = false;
            if (!float.TryParse(time3, NumberStyles.Any, CultureInfo.InvariantCulture, out t3)) ok = false;
            if (!float.TryParse(periods, NumberStyles.Any, CultureInfo.InvariantCulture, out n)) ok = false;
            if (n <= 0f) ok = false;

            if (!ok)
            {
                Debug.LogWarning($"Wiersz {i + 1} pominięty – niepoprawne dane.");
                continue;
            }

            // okres jednego wahnięcia
            t1 /= n;
            t2 /= n;
            t3 /= n;

            lengths.Add(L);
            times.Add(new float[] { t1, t2, t3 });

            csv.AppendLine($"{i + 1},{L},{t1},{t2},{t3},{n}");
        }
        /*
        // fallback: brak danych lub wszystko złe
        if (!anyUserData || lengths.Count == 0)
        {
            Debug.Log("Brak poprawnych danych z UI → używam wbudowanych pomiarów.");

            lengths = new List<float>() { 0.62f, 0.60f, 0.38f, 0.48f, 0.39f };
            times = new List<float[]>
        {
            new float[] { 1.668f, 1.654f, 1.655f },
            new float[] { 1.649f, 1.632f, 1.663f },
            new float[] { 1.325f, 1.316f, 1.326f },
            new float[] { 1.495f, 1.478f, 1.487f },
            new float[] { 1.336f, 1.352f, 1.344f }
        };
        }
        */
        SpawnVRPlot(lengths, times);
    }



    private void SpawnVRPlot(List<float> lengths, List<float[]> times)
    {
        if (vrPlotPrefab == null)
        {
            Debug.LogWarning("⚠️ Brak przypisanego prefab’u wykresu VR!");
            return;
        }

        foreach (var p in GameObject.FindGameObjectsWithTag("VRPlot"))
            Destroy(p);

        foreach (var l in GameObject.FindGameObjectsWithTag("VRLabels"))
            Destroy(l);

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
        plotGO.name = "VR_Plot_Export";
        plotGO.tag = "VRPlot";

        PendulumPlot_VR plotComponent = plotGO.GetComponentInChildren<PendulumPlot_VR>();
        if (plotComponent != null)
        {
            plotComponent.PlotFromData(lengths, times);
            plotComponent.SaveGraphScreenshot("wykres_full.png");
        }
    }
}
