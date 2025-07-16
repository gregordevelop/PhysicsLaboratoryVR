using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PendulumBallController : MonoBehaviour
{
    private Rigidbody rb;
    private FixedJoint joint;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    public Rigidbody pendulumRod; // PRZYPISZ PRĘT WAHADŁA W INSPECTORZE!

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        joint = gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = pendulumRod; // Połącz na starcie z prętem

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        rb.isKinematic = true;
        if (joint != null)
        {
            Destroy(joint); // Odłącz piłeczkę od wahadła
        }
    }

    void OnRelease(SelectExitEventArgs args)
    {
        rb.isKinematic = false;
        joint = gameObject.AddComponent<FixedJoint>(); // Połącz ponownie
        joint.connectedBody = pendulumRod;
    }
}
