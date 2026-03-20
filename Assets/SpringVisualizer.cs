using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SpringVisualizer : MonoBehaviour
{
    [Header("Sprężyna wizualna")]
    public Transform anchor;
    public Transform mass;

    [Tooltip("Liczba pełnych zwojów w środkowej części")]
    public int coilCount = 6;

    [Tooltip("Promień spirali (od osi sprężyny)")]
    public float coilRadius = 0.04f;

    [Tooltip("Liczba punktów na zwój (gładkość)")]
    [Range(10, 200)] public int pointsPerCoil = 80;

    [Tooltip("Współczynnik ściśnięcia spirali (większe = ciaśniejsze zwoje)")]
    [Range(0.5f, 5f)] public float compressionFactor = 1.5f;

    [Tooltip("Długość prostego odcinka na początku i końcu (procent całej długości)")]
    [Range(0f, 0.8f)] public float straightSectionFraction = 0.15f;

    [Header("Końcówki sprężyny")]
    [Tooltip("Dodatkowe wydłużenie górnego pręta (metry)")]
    [Range(0f, 0.2f)] public float topRodExtraLength = 0.05f;

    [Tooltip("Średnica (grubość) prostych drutów na końcu sprężyny")]
    public float rodThickness = 0.02f;

    [Tooltip("Kolor prostych końców")]
    public Color rodColor = new Color(0.9f, 0.9f, 0.9f);

    private LineRenderer line;
    private GameObject topRod;
    private GameObject bottomRod;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        CreateEndRods();
    }

    private float lastLogTime = 0f;

    void LateUpdate()
    {
        if (Time.timeSinceLevelLoad < 0.2f) return; // 🔹 poczekaj 0.2 sekundy
        if (anchor == null || mass == null || line == null) return;
        float currentLength = Vector3.Distance(anchor.position, mass.position);
        // Log co 1 sekundę
        if (Time.time - lastLogTime > 1f)
        {
            Debug.Log($"Długość sprężyny: {currentLength:F3} m");
            lastLogTime = Time.time;
        }
        Vector3 start = anchor.position;
        Vector3 end = mass.position;
        Vector3 dir = end - start;
        float dist = dir.magnitude;

        int totalPoints = coilCount * pointsPerCoil + 20;
        line.positionCount = totalPoints + 1;

        Vector3 up = Vector3.Cross(dir.normalized, Vector3.right);
        if (up.magnitude < 0.1f)
            up = Vector3.Cross(dir.normalized, Vector3.up);
        up.Normalize();

        // 🔹 dodane wydłużenie górnego odcinka
        float straightLenTop = dist * straightSectionFraction + topRodExtraLength;
        float straightLenBottom = dist * straightSectionFraction;

        float spiralLen = (dist - straightLenTop - straightLenBottom) / compressionFactor;

        Vector3 spiralStart = start + dir.normalized * straightLenTop;
        Vector3 spiralEnd = end - dir.normalized * straightLenBottom;

        for (int i = 0; i <= totalPoints; i++)
        {
            float t = (float)i / totalPoints;
            Vector3 pos;

            // górny prosty odcinek
            float totalStraightTop = straightLenTop / dist;
            float totalStraightBottom = straightLenBottom / dist;

            if (t < totalStraightTop)
            {
                float localT = t / totalStraightTop;
                pos = Vector3.Lerp(start, spiralStart, localT);
            }
            else if (t > 1f - totalStraightBottom)
            {
                float localT = (t - (1f - totalStraightBottom)) / totalStraightBottom;
                pos = Vector3.Lerp(spiralEnd, end, localT);
            }
            else
            {
                float spiralT = (t - totalStraightTop) / (1f - totalStraightTop - totalStraightBottom);
                pos = spiralStart + (spiralEnd - spiralStart) * spiralT;

                float angle = spiralT * coilCount * 2f * Mathf.PI * compressionFactor;
                pos += up * Mathf.Sin(angle) * coilRadius;
                pos += Vector3.Cross(up, dir.normalized) * Mathf.Cos(angle) * coilRadius;
            }

            line.SetPosition(i, pos);
        }

        UpdateEndRods(start, spiralStart, spiralEnd, end);
    }

    void CreateEndRods()
    {
        topRod = new GameObject("TopRod");
        bottomRod = new GameObject("BottomRod");

        var topLine = topRod.AddComponent<LineRenderer>();
        var botLine = bottomRod.AddComponent<LineRenderer>();

        SetupRodLine(topLine);
        SetupRodLine(botLine);
    }

    void SetupRodLine(LineRenderer lr)
    {
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = rodThickness;
        lr.endWidth = rodThickness;
        lr.startColor = rodColor;
        lr.endColor = rodColor;
        lr.positionCount = 2;
        lr.useWorldSpace = true;
    }

    void UpdateEndRods(Vector3 start, Vector3 spiralStart, Vector3 spiralEnd, Vector3 end)
    {
        if (topRod != null)
        {
            var lr = topRod.GetComponent<LineRenderer>();
            lr.SetPosition(0, start);
            lr.SetPosition(1, spiralStart);
        }

        if (bottomRod != null)
        {
            var lr = bottomRod.GetComponent<LineRenderer>();
            lr.SetPosition(0, spiralEnd);
            lr.SetPosition(1, end);
        }
    }

}
