using UnityEngine;

public class VerticalBillboard : MonoBehaviour
{
    [Tooltip("Do czego tooltip ma być skierowany — jeśli puste, automatycznie użyje kamery.")]
    public Transform target;

    void Start()
    {
        // 🔹 Obracamy tooltip o 180° na starcie, bo TextMesh patrzy w -Z
        transform.Rotate(0f, 180f, 0f, Space.Self);
    }

    void LateUpdate()
    {
        // jeśli nie ustawiono targetu, użyj kamery
        if (target == null && Camera.main != null)
            target = Camera.main.transform;

        if (target == null) return;

        // Kierunek do celu, bez komponentu Y (żeby nie odwracało pionowo)
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude < 0.0001f)
            toTarget = transform.forward;

        // Obrót tylko w poziomie
        Quaternion flatLook = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        transform.rotation = flatLook;

        // 🔹 UWAGA: zmiana warunku — teraz obracamy gdy DOT > 0 (czyli przodem)
        Vector3 camDir = Camera.main.transform.forward;
        if (Vector3.Dot(transform.forward, camDir) > 0f)
        {
            transform.Rotate(0f, 180f, 0f, Space.Self);
        }
    }
}
