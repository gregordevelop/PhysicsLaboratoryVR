using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ProtractorTooltipHandler : MonoBehaviour
{
    [Tooltip("Obiekt tooltipa (np. napis 'Kątomierz'), który ma znikać po podniesieniu.")]
    public GameObject tooltipObject;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        if (grab == null)
        {
            Debug.LogError("⚠ Brak komponentu XRGrabInteractable na kątomierzu!");
            return;
        }

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    private void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (tooltipObject != null)
            tooltipObject.SetActive(false);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (tooltipObject != null)
            tooltipObject.SetActive(true);
    }
}
