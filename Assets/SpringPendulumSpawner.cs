#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using System.Collections;

public class SpringPendulumSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject pendulumPrefab;
    public GameObject tablePrefab;
    public GameObject timerPrefab;
    public GameObject rulerPrefab;

    [Header("Spawning Settings")]
    public int pendulumsToSpawn = 5;
    public Vector3 basePosition = new Vector3(4f, 1.977f, -1.7f);
    public float xOffset = -2.0f;

    [Header("Spring Parameters")]
    [Tooltip("Naturalna długość sprężyny (m)")]
    public float springLength = 0.3f;
    [Tooltip("Minimalna długość sprężyny (m)")]
    public float springMinLength = 0.05f;
    [Range(5f, 200f)] public float springStrength = 40f;
    [Range(0f, 10f)] public float springDamper = 0.2f;
    [Range(0f, 20f)] public float springNonlinearity = 8f;

    [Header("Mass Settings")]
    public float minMass = 0.1f;
    public float maxMass = 0.5f;

    [Header("Label Settings")]
    public Color labelColor = Color.black;
    public float labelCharacterSize = 0.08f;
    public Vector3 labelOffset = new Vector3(0, 0.25f, 0);
    public bool labelBold = true;
    public FontStyle labelFontStyle = FontStyle.Normal;

    [Header("Positions on Top of the Table")]
    public Vector3 timerPositionOnTable = new Vector3(-0.2f, 1.0f, 0f);
    public Vector3 rulerPositionOnTable = new Vector3(0.6f, 1.0f, 0f);
    public Vector3 tableSideOffset = new Vector3(0.8f, 0f, 0f);

    void Start()
    {
        ClearSpawnedObjects();
        SpawnSceneSetup();
    }

    //────────────────────────────────────────────────────────────
    void SpawnSpringPendulum(int index, Vector3 anchorPos)
    {
        float massValue = Random.Range(minMass, maxMass);
        GameObject pendulumGO = Instantiate(pendulumPrefab, anchorPos, Quaternion.identity);
        pendulumGO.name = "SpringPendulum_" + index;

        // Ustaw orientację
        pendulumGO.transform.rotation = Quaternion.Euler(-90f, 0f, 90f);

        Transform anchor = pendulumGO.transform.Find("AnchorPoint");
        Transform ball = pendulumGO.transform.Find("Ball");

        if (anchor == null || ball == null)
        {
            Debug.LogError("❌ Prefab wahadła sprężynowego jest nieprawidłowy!");
            return;
        }

        // --- Obliczenia teoretyczne ---
        float g = Physics.gravity.magnitude;
        float stretch = (massValue * g) / springStrength; // ΔL = mg/k
        float equilibriumLength = springLength + stretch; // L_eq = L0 + ΔL
        float period = 2f * Mathf.PI * Mathf.Sqrt(massValue / springStrength); // Teoretyczny okres drgań

        // --- Pozycja początkowa (nierozciągnięta sprężyna) ---
        ball.position = anchor.position + Vector3.down * springLength;

        // --- Anchor (stały punkt) ---
        Rigidbody anchorRb = anchor.GetComponent<Rigidbody>();
        if (anchorRb == null)
        {
            anchorRb = anchor.gameObject.AddComponent<Rigidbody>();
            anchorRb.isKinematic = true;
        }

        // --- Kula ---
        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null)
            ballRb = ball.gameObject.AddComponent<Rigidbody>();

        ballRb.useGravity = true;
        ballRb.isKinematic = false;
        ballRb.mass = massValue;
        ballRb.linearDamping = 0f;
        ballRb.angularDamping = 0f;
        ballRb.solverIterations = 20;
        ballRb.solverVelocityIterations = 20;
        /*ballRb.constraints = RigidbodyConstraints.FreezePositionX |
                             RigidbodyConstraints.FreezePositionZ |
                             RigidbodyConstraints.FreezeRotation;*/

        if (ball.GetComponent<Collider>() == null)
            ball.gameObject.AddComponent<SphereCollider>();

        // --- Usuń stary SpringJoint, jeśli istnieje ---
        SpringJoint spring = ball.GetComponent<SpringJoint>();
        if (spring != null)
            DestroyImmediate(spring);

        // --- Dodaj nieliniową sprężynę ---
        var nonlinear = ball.GetComponent<NonlinearSpring>();
        if (nonlinear == null)
            nonlinear = ball.gameObject.AddComponent<NonlinearSpring>();

        nonlinear.anchor = anchor;
        nonlinear.baseSpring = springStrength;
        nonlinear.nonlinearity = springNonlinearity;
        nonlinear.restLength = springLength;
        nonlinear.minLength = springMinLength;
        nonlinear.GetComponent<Rigidbody>().linearDamping = springDamper;

        // --- Wizualizacja sprężyny ---
        var visualizer = pendulumGO.GetComponentInChildren<SpringVisualizer>();
        if (visualizer != null)
        {
            visualizer.anchor = anchor;
            visualizer.mass = ball;
        }

        // --- Etykieta z masą ---
        GameObject label = new GameObject("MassLabel");
        label.transform.SetParent(ball);
        label.transform.localPosition = labelOffset;
        label.transform.localRotation = Quaternion.identity;

        var text = label.AddComponent<TextMesh>();
        text.text = $"{massValue:F2} kg"; // tylko masa
        text.characterSize = labelCharacterSize;
        text.color = labelColor;
        text.fontStyle = labelBold ? FontStyle.Bold : labelFontStyle;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        label.AddComponent<FaceCamera>();

        // --- Log danych teoretycznych ---
        Debug.Log($"✅ Pendulum {index}: m={massValue:F2} kg | ΔL={stretch:F3} m | L_eq={equilibriumLength:F3} m | Teoretyczny okres T={period:F3} s");

        // --- Po 0.5 s sprawdź, jak faktycznie się rozciągnęło ---
        StartCoroutine(LogEquilibriumAfterDelay(index, anchor, ball, equilibriumLength));
    }

    private IEnumerator LogEquilibriumAfterDelay(int index, Transform anchor, Transform ball, float theoreticalEq)
    {
        yield return new WaitForSeconds(0.5f);
        float realLength = Vector3.Distance(anchor.position, ball.position);
        Debug.Log($"📏 Pendulum {index}: długość po 0.5s = {realLength:F3} m (teoria: {theoreticalEq:F3} m)");
    }

#if UNITY_EDITOR
    [ContextMenu("Spawn Scene Setup")]
    public void SpawnSceneSetup()
    {
        ClearSpawnedObjects();

        for (int i = 0; i < pendulumsToSpawn; i++)
        {
            Vector3 anchorPos = basePosition + new Vector3(i * xOffset, 0f, 0f);
            Vector3 tablePos = new Vector3(anchorPos.x, 0, anchorPos.z);

            GameObject tableInstance = PrefabUtility.InstantiatePrefab(tablePrefab) as GameObject;
            tableInstance.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            tableInstance.transform.position = tablePos + tableSideOffset;

            Collider tableCol = tableInstance.GetComponent<Collider>();
            if (tableCol != null)
                tableInstance.transform.position += Vector3.up * tableCol.bounds.extents.y;

            tableInstance.name = "Table_Setup_" + i;
            float tableTopY = (tableCol != null) ? tableCol.bounds.max.y : tableInstance.transform.position.y;

            GameObject timerInstance = PrefabUtility.InstantiatePrefab(timerPrefab) as GameObject;
            Collider timerCol = timerInstance.GetComponent<Collider>();
            Vector3 timerPos = new Vector3(
                tableInstance.transform.position.x + timerPositionOnTable.x,
                tableTopY,
                tableInstance.transform.position.z + timerPositionOnTable.z
            );
            if (timerCol != null)
                timerPos.y = tableTopY + timerCol.bounds.extents.y + timerPositionOnTable.y;
            else
                timerPos.y = tableTopY + 0.01f + timerPositionOnTable.y;
            timerInstance.transform.position = timerPos;
            timerInstance.name = "Timer_" + i;

            GameObject rulerInstance = PrefabUtility.InstantiatePrefab(rulerPrefab) as GameObject;
            Collider rulerCol = rulerInstance.GetComponent<Collider>();
            Vector3 rulerPos = new Vector3(
                tableInstance.transform.position.x + rulerPositionOnTable.x,
                tableTopY,
                tableInstance.transform.position.z + rulerPositionOnTable.z
            );
            if (rulerCol != null)
                rulerPos.y = tableTopY + rulerCol.bounds.extents.y + rulerPositionOnTable.y;
            else
                rulerPos.y = tableTopY + 0.01f + rulerPositionOnTable.y;
            rulerInstance.transform.position = rulerPos;
            rulerInstance.name = "Ruler_" + i;

            SpawnSpringPendulum(i, anchorPos);
        }

        Debug.Log("✅ Scene setup spawned successfully (Spring Pendulums + Ruler + Timer)!");
        Debug.Log($"📘 Teoretyczne okresy: T = 2π√(m/k), gdzie k={springStrength:F1} N/m");
        Debug.Log($"m=0.10 kg → T=0.314 s | m=0.18 kg → T=0.420 s | m=0.25 kg → T=0.497 s | m=0.38 kg → T=0.608 s | m=0.50 kg → T=0.702 s");
    }

    [ContextMenu("Clear Spawned Objects")]
    public void ClearSpawnedObjects()
    {
        var toRemove = new System.Collections.Generic.List<GameObject>();
        foreach (Transform t in FindObjectsOfType<Transform>())
        {
            if (t.name.StartsWith("Table_Setup_") ||
                t.name.StartsWith("Timer_") ||
                t.name.StartsWith("Ruler_") ||
                t.name.StartsWith("SpringPendulum_"))
            {
                toRemove.Add(t.gameObject);
            }
        }

        foreach (var obj in toRemove)
        {
            if (!Application.isPlaying)
                GameObject.DestroyImmediate(obj);
            else
                GameObject.Destroy(obj);
        }

        Debug.Log("🗑️ Scene setup cleared.");
    }
#endif
}
