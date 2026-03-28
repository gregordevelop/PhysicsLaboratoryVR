using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ResetButtonController : MonoBehaviour
{
    public StopwatchControllerlight stopwatchControllerlight;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnButtonPressed);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnButtonPressed);
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        if (stopwatchControllerlight != null)
            stopwatchControllerlight.ResetStopwatch();
    }
}
