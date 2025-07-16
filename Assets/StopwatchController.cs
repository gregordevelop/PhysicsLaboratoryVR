using TMPro;
using UnityEngine;

public class StopwatchController : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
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
        isRunning = !isRunning;
    }

    public void ResetStopwatch()
    {
        isRunning = false;
        time = 0f;
        textDisplay.text = "0.00 s";
    }
}

