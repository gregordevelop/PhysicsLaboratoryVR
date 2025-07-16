using UnityEngine;

public class RulerTicks : MonoBehaviour
{
    [Header("Prefab kreski (tick)")]
    public GameObject tickPrefab;

    [Header("Ustawienia linijki")]
    public float physicalLength = 0.5f; // 50 cm
    public int tickCount = 50; // co 1 cm
    public int majorEvery = 10; // co 10 cm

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
    public float numberYOffset = 0.5f; // <-- nowy offset w osi Z

    void Start()
    {
        float unityLength = 1.0f; // od -0.5 do +0.5
        float unitsPerCm = unityLength / (physicalLength * 100f); // 0.02
        float startX = -unityLength / 2f;

        for (int i = 0; i <= tickCount; i++)
        {
            float cmValue = i;
            float x = startX + (cmValue * unitsPerCm);

            bool isMajor = (i % majorEvery) == 0;

            GameObject tick = Instantiate(tickPrefab, transform);
            tick.transform.localPosition = new Vector3(x, tickYOffset, 0f);
            tick.transform.localScale = new Vector3(0.001f, 0.001f, isMajor ? majorTickDepth : minorTickDepth);

            Renderer r = tick.GetComponent<Renderer>();
            if (r != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = isMajor ? majorColor : minorColor;
                r.material = mat;
            }

            if (isMajor && addNumbers)
            {
                GameObject label = new GameObject("Label_" + cmValue);
                label.transform.SetParent(transform);

                float zOffset = 0.5f; // Nad kresk¹ w osi Z
                label.transform.localPosition = new Vector3(x, tickYOffset, zOffset);

                TextMesh text = label.AddComponent<TextMesh>();
                text.text = cmValue.ToString("F0");
                text.characterSize = 0.0005f;
                text.fontSize = 100;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.color = Color.black;

                // Ustaw rotacjê poziomo na linijce (tekst le¿y p³asko, patrzy w górê z przodu)
                label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }


        }
    }
}
