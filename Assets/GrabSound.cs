using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
[RequireComponent(typeof(AudioSource))]
public class GrabSound : MonoBehaviour
{
    public AudioClip grabClip;
    public AudioClip releaseClip;

    private AudioSource audioSource;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Subskrybujemy zdarzenia grab/release
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (grabClip != null)
            audioSource.PlayOneShot(grabClip);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (releaseClip != null)
            audioSource.PlayOneShot(releaseClip);
    }

    void OnDestroy()
    {
        // Wa�ne � odsubskrybowanie, �eby unikn�� b��d�w po zniszczeniu obiektu
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }
}
