using UnityEngine;


public class DisableLocomotion : MonoBehaviour
{
    void Start()
    {
        foreach (var provider in GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.Locomotion.LocomotionProvider>())
            provider.enabled = false;
    }
}

