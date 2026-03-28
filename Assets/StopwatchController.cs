using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class StopwatchController : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;          // Wyświetla aktualny czas
    public TextMeshProUGUI historyDisplay;       // Wyświetla poprzednie pomiary
    public GameObject tooltip;                   // Tooltip VR

    private bool isRunning = false;
    private float time = 0f;
    private List<float> lastTimes = new List<float>();  // Lista ostatnich pomiarów

    void Update()
    {
        if (isRunning)
            time += Time.deltaTime;

        if (textDisplay != null)
            textDisplay.text = time.ToString("F2") + " s";
    }

    public void ToggleStopwatch()
    {
        if (!isRunning)
        {
            // Jeśli to pierwsze kliknięcie – uruchamiamy stoper
            isRunning = true;
        }
        else
        {
            // Zapisujemy pomiar
            lastTimes.Add(time);

            // Wyświetlamy historię pomiarów (ostatnie 3)
            UpdateHistoryText();

            // Jeśli to trzeci zapis – zatrzymujemy stoper
            if (lastTimes.Count >= 3)
            {
                isRunning = false;
            }
        }
    }

    private void UpdateHistoryText()
    {
        if (historyDisplay == null) return;

        // Tworzymy tekst z ostatnich pomiarów
        string historyText = "Pomiary\n";
        int startIndex = Mathf.Max(0, lastTimes.Count - 3);

        for (int i = startIndex; i < lastTimes.Count; i++)
        {
            historyText += $"{i + 1}. {lastTimes[i]:F2} s\n";
        }

        historyDisplay.text = historyText;
    }

    public void ResetStopwatch()
    {
        isRunning = false;
        time = 0f;
        lastTimes.Clear();

        if (textDisplay != null)
            textDisplay.text = "0.00 s";

        if (historyDisplay != null)
            historyDisplay.text = "";
    }

    // Wywoływane, gdy gracz podnosi stoper
    public void OnPickedUp()
    {
        if (tooltip != null)
            tooltip.SetActive(false);
    }
}
