using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ResetButtonController : MonoBehaviour
{
    public StopwatchController stopwatchController;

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
        if (stopwatchController != null)
            stopwatchController.ResetStopwatch();
    }
}
