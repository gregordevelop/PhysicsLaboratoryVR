using UnityEngine;

public class RulerTicks : MonoBehaviour
{
    [Header("Prefab kreski (tick)")]
    public GameObject tickPrefab;

    [Header("Ustawienia linijki (wizualne)")]
    public float physicalLength = 0.7f;   // tylko informacyjnie, nie wpływa na skalowanie
    public int tickCount = 70;
    public int majorEvery = 10;

    [Header("Kolory")]
    public Color minorColor = Color.black;
    public Color majorColor = Color.red;

    [Header("Rozmiar kreski (Z)")]
    public float minorTickDepth = 0.01f;
    public float majorTickDepth = 0.03f;

    [Header("Pozycja Y kreski")]
    public float tickYOffset = 0.001f;

    [Header("Numerki")]
    public bool addNumbers = true;
    public float numberYOffset = 0.005f;

    void Start()
    {
        // Stała długość lokalna 1.0f → ticki zawsze od -0.5 do +0.5
        float unityLength = 1.0f;
        float startX = -unityLength / 2f;
        float tickSpacing = unityLength / tickCount;

        Vector3 upDir = transform.up;
        bool flipped = Vector3.Dot(upDir, Vector3.up) < 0f;
        float ySign = flipped ? -1f : 1f;
        float zSign = flipped ? -1f : 1f;

        for (int i = 0; i <= tickCount; i++)
        {
            float cmValue = i;
            float x = startX + (i * tickSpacing);
            bool isMajor = (i % majorEvery) == 0;

            // --- Tick ---
            GameObject tick = Instantiate(tickPrefab, transform);
            tick.name = "Tick_" + cmValue;
            tick.transform.localPosition = new Vector3(x, ySign * tickYOffset, 0f);
            tick.transform.localScale = new Vector3(0.001f, 0.001f, isMajor ? majorTickDepth : minorTickDepth);

            Renderer r = tick.GetComponent<Renderer>();
            if (r != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = isMajor ? majorColor : minorColor;
                r.material = mat;
            }

            // --- Numerki ---
            if (isMajor && addNumbers && i != 0 && i != tickCount)
            {
                GameObject label = new GameObject("Label_" + cmValue);
                label.transform.SetParent(transform);
                label.transform.localPosition = new Vector3(x, ySign * (tickYOffset + numberYOffset), zSign * 0.02f);

                var text = label.AddComponent<TextMesh>();
                text.text = cmValue.ToString("F0");
                text.characterSize = 0.0005f;
                text.fontSize = 150;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.color = Color.black;

                label.transform.localRotation = Quaternion.Euler(ySign * 90f, 0f, 0f);
            }
        }

        Debug.Log($"📏 Ticki rozłożone równomiernie na długości lokalnej: {unityLength} jednostek (niezależnie od skali modelu).");
    }
}
