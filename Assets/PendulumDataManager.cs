using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO; // Potrzebne do zapisu pliku
using System.Text; // Potrzebne do budowania stringa CSV
using UnityEngine.EventSystems;


public class PendulumDataManager : MonoBehaviour
{
    [Header("Referencje UI")]
    [SerializeField] private GameObject rowPrefab; // Prefab naszego wiersza
    [SerializeField] private Transform rowsContainer; // Kontener z Vertical Layout Group
    [SerializeField] private Button addRowButton;
    [SerializeField] private Button exportButton;

    [Header("Ustawienia")]
    [SerializeField] private int initialRowCount = 5; // Liczba wierszy tworzona na starcie

    // Lista przechowuj¹ca referencje do utworzonych wierszy
    private List<GameObject> measurementRows = new List<GameObject>();

    void Start()
    {
        // Podpiêcie funkcji do przycisków
        addRowButton.onClick.AddListener(AddMeasurementRow);
        exportButton.onClick.AddListener(ExportToCSV);

        // Stworzenie pocz¹tkowych wierszy
        for (int i = 0; i < initialRowCount; i++)
        {
            AddMeasurementRow();
        }
    }

    public void AddMeasurementRow()
    {
        // Stwórz now¹ instancjê wiersza z prefabu
        GameObject newRow = Instantiate(rowPrefab, rowsContainer);

        // Zaktualizuj numer porz¹dkowy wiersza
        TMP_Text rowNumberText = newRow.GetComponentInChildren<TMP_Text>();
        if (rowNumberText != null)
        {
            rowNumberText.text = (measurementRows.Count + 1).ToString() + ".";
        }

        // Dodaj nowy wiersz do listy
        measurementRows.Add(newRow);
    }

    public void ExportToCSV()
    {
        StringBuilder csv = new StringBuilder();

        string[] headers = { "Lp", "Dlugosc_nici_m", "Czas1_s", "Czas2_s", "Czas3_s" };
        csv.AppendLine(string.Join(",", headers));

        for (int i = 0; i < measurementRows.Count; i++)
        {
            GameObject row = measurementRows[i];
            TMP_InputField[] inputs = row.GetComponentsInChildren<TMP_InputField>();

            if (inputs.Length == 4)
            {
                string lp = (i + 1).ToString();
                string length = inputs[0].text.Replace(",", ".");
                string time1 = inputs[1].text.Replace(",", ".");
                string time2 = inputs[2].text.Replace(",", ".");
                string time3 = inputs[3].text.Replace(",", ".");

                string line = string.Join(",", new string[] { lp, length, time1, time2, time3 });
                csv.AppendLine(line);
            }
        }

        string filePath = Path.Combine(Application.persistentDataPath, "pomiary_wahadel.csv");

        try
        {
            File.WriteAllText(filePath, csv.ToString());
            Debug.Log($"<color=green>Pomyœlnie wyeksportowano dane do pliku CSV pod œcie¿k¹: {filePath}</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"<color=red>B³¹d podczas zapisu pliku CSV: {e.Message}</color>");
        }

        // ===>>>  TUTAJ JEST ROZWI¥ZANIE  <<<===
        // Odznacz aktualnie wybrany obiekt (czyli przycisk "Eksportuj")
        EventSystem.current.SetSelectedGameObject(null);
    }
}
