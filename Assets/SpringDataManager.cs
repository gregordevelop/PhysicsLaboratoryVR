using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Collections;
using System.Globalization;


public class SpringDataManager : MonoBehaviour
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
    // ✅ EXPORT + fallback jak w wahadle
    //────────────────────────────────────────────────────────────
    public void ExportToCSV()
    {
        StringBuilder csv = new StringBuilder();
        string[] headers = { "Lp", "Masa_kg", "Czas1_s", "Czas2_s", "Czas3_s", "Liczba_drgan" };
        csv.AppendLine(string.Join(",", headers));

        var masses = new List<float>();
        var periods = new List<float[]>();
        bool anyUserData = false;

        for (int i = 0; i < measurementRows.Count; i++)
        {
            GameObject row = measurementRows[i];

            // Jeśli prefab jest prosty i masz dokładnie 5 inputów w odpowiedniej kolejności,
            // możesz dalej używać indeksów:
            TMP_InputField[] inputs = row.GetComponentsInChildren<TMP_InputField>();
            if (inputs.Length < 5) continue;

            string mass = inputs[0].text.Trim().Replace(",", ".");
            string time1 = inputs[1].text.Trim().Replace(",", ".");
            string time2 = inputs[2].text.Trim().Replace(",", ".");
            string time3 = inputs[3].text.Trim().Replace(",", ".");
            string nStr = inputs[4].text.Trim().Replace(",", ".");

            if (!string.IsNullOrWhiteSpace(mass) ||
                !string.IsNullOrWhiteSpace(time1) ||
                !string.IsNullOrWhiteSpace(time2) ||
                !string.IsNullOrWhiteSpace(time3))
            {
                anyUserData = true;
            }

            // --- deklaracje + parsowanie krok po kroku (jak w wahadle) ---
            float m = 0f, t1 = 0f, t2 = 0f, t3 = 0f, n = 0f;
            bool ok = true;

            if (!float.TryParse(mass, NumberStyles.Any, CultureInfo.InvariantCulture, out m)) ok = false;
            if (!float.TryParse(time1, NumberStyles.Any, CultureInfo.InvariantCulture, out t1)) ok = false;
            if (!float.TryParse(time2, NumberStyles.Any, CultureInfo.InvariantCulture, out t2)) ok = false;
            if (!float.TryParse(time3, NumberStyles.Any, CultureInfo.InvariantCulture, out t3)) ok = false;
            if (!float.TryParse(nStr, NumberStyles.Any, CultureInfo.InvariantCulture, out n)) ok = false;
            if (n <= 0f) ok = false;

            if (!ok)
            {
                Debug.LogWarning($"[Sprężyna] Wiersz {i + 1} pominięty – niepoprawne dane.");
                continue;
            }

            float T1 = t1 / n;
            float T2 = t2 / n;
            float T3 = t3 / n;

            masses.Add(m);
            periods.Add(new float[] { T1, T2, T3 });

            csv.AppendLine($"{i + 1},{m},{t1},{t2},{t3},{n}");
        }
        /*
        // Fallback: brak danych lub wszystko źle
        if (!anyUserData || masses.Count == 0)
        {
            Debug.Log("Brak poprawnych danych sprężyny → używam wbudowanych pomiarów.");

            // ► MASY
            masses = new List<float>
        {
            0.94f,
            0.53f,
            0.85f,
            0.16f,
            0.97f
        };

            // ► OKRESY T = t/n (n = 10)
            periods = new List<float[]>
        {
            new float[]{ 9.71f/10f, 9.64f/10f, 9.24f/10f },
            new float[]{ 7.28f/10f, 7.52f/10f, 7.43f/10f },
            new float[]{ 9.03f/10f, 8.79f/10f, 8.82f/10f },
            new float[]{ 3.69f/10f, 3.67f/10f, 3.65f/10f },
            new float[]{ 9.78f/10f, 9.58f/10f, 9.55f/10f }
        };
        }
        */
        // zapis CSV
        string filePath = Path.Combine(Application.persistentDataPath, "pomiary_sprezyna.csv");
        File.WriteAllText(filePath, csv.ToString());

        // wykres
        SpawnVRPlot(masses, periods);
    }


    //────────────────────────────────────────────────────────────
    private void SpawnVRPlot(List<float> masses, List<float[]> periods)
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
        plotGO.name = "VR_Plot_Spring";
        plotGO.tag = "VRPlot";

        SpringPlot_VR plot = plotGO.GetComponentInChildren<SpringPlot_VR>();

        if (plot != null)
        {
            plot.PlotFromData(masses, periods);
            Debug.Log("✅ Wygenerowano wykres sprężyny.");
        }
        else
        {
            Debug.LogError("❌ Prefab nie zawiera SpringPlot_VR!");
        }
    }
}
