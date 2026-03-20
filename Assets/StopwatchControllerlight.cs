using TMPro;
using UnityEngine;

public class StopwatchControllerlight : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;  // Wyœwietla aktualny czas
    public GameObject tooltip;           // Tooltip VR (opcjonalny)

    private bool isRunning = false;
    private float time = 0f;

    void Update()
    {
        if (isRunning)
            time += Time.deltaTime;

        if (textDisplay != null)
            textDisplay.text = time.ToString("F2") + " s";
    }

    public void ToggleStopwatch()
    {
        // Zmienia stan stopera (Start/Stop)
        isRunning = !isRunning;
    }

    public void ResetStopwatch()
    {
        // Resetuje czas i zatrzymuje stoper
        isRunning = false;
        time = 0f;

        if (textDisplay != null)
            textDisplay.text = "0.00 s";
    }

    // Gdy gracz podnosi stoper – np. w VR
    public void OnPickedUp()
    {
        if (tooltip != null)
            tooltip.SetActive(false);
    }
}
