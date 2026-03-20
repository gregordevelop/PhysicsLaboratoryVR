using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class NonlinearSpring : MonoBehaviour
{
    [Header("Parametry sprężyny")]
    public Transform anchor;
    public float baseSpring = 40f;
    public float nonlinearity = 5f;
    public float restLength = 0.3f;
    public float minLength = 0.05f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (anchor != null)
        {
            float g = Physics.gravity.magnitude;
            float stretch = (rb.mass * g) / baseSpring;
            float equilibriumLength = restLength + stretch;
            Debug.Log($"🧩 {name}: m={rb.mass:F2} kg → ΔL={stretch:F3} m → L_eq={equilibriumLength:F3} m");
        }
    }

    void FixedUpdate()
    {
        if (anchor == null) return;

        Vector3 dir = rb.position - anchor.position; // kierunek z anchor do kulki
        float currentLen = dir.magnitude;
        Vector3 normalized = dir.normalized;

        // Nie pozwól na skrócenie poniżej minLength
        float clampedLen = Mathf.Max(currentLen, minLength);

        float extension = clampedLen - restLength; // dodatnie, gdy rozciągnięta
        float k = baseSpring;

        // Przy mocnym ściśnięciu – wzrost sztywności
        if (clampedLen < restLength)
        {
            float compressionRatio = Mathf.Clamp01((restLength - clampedLen) / (restLength - minLength));
            k *= (1f + nonlinearity * compressionRatio * compressionRatio);
        }

        // Siła Hooke’a
        Vector3 force = -normalized * k * extension; // kierunek: w stronę anchor
        rb.AddForce(force, ForceMode.Force);
    }
}
