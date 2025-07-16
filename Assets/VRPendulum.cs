using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class VRPendulum : MonoBehaviour
{
    private Rigidbody rb;
    private FixedJoint currentJoint;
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
        var interactorRb = args.interactorObject.transform.GetComponentInParent<Rigidbody>();
        if (interactorRb != null)
        {
            currentJoint = gameObject.AddComponent<FixedJoint>();
            currentJoint.connectedBody = interactorRb;
            currentJoint.breakForce = Mathf.Infinity; // lub np. 100f jeśli chcesz, by mogło się urwać
        }
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (currentJoint != null)
        {
            Destroy(currentJoint);
        }
    }
}
