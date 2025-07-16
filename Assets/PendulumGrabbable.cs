using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PendulumGrabbable : MonoBehaviour
{
    private Rigidbody rb;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        rb.isKinematic = true; // Wyłącz fizykę podczas chwytania
    }

    void OnRelease(SelectExitEventArgs args)
    {
        rb.isKinematic = false; // Włącz fizykę po puszczeniu
    }
}
