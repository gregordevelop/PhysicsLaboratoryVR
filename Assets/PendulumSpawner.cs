using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PendulumSpawner : MonoBehaviour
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

    [Header("Pendulum Randomization")]
    private float ropeLengthMin = 0.3f;
    private float ropeLengthMax = 0.7f;

    [Header("Positions on Top of the Table")]
    [Tooltip("Lokalna pozycja timera NA BLACIE stołu")]
    public Vector3 timerPositionOnTable = new Vector3(-0.4f, 1.0f, 0f);

    [Tooltip("Lokalna pozycja linijki NA BLACIE stołu")]
    public Vector3 rulerPositionOnTable = new Vector3(0.6f, 1.0f, 0f);

    void Start()
    {
        ClearSpawnedObjects();
        SpawnSceneSetup();
    }

    void SpawnPendulum(int index, Vector3 anchorPos)
    {
        float ropeLength = Random.Range(ropeLengthMin, ropeLengthMax);

        GameObject pendulumGO = Instantiate(pendulumPrefab, anchorPos, Quaternion.identity);
        pendulumGO.name = "Pendulum_" + index;

        pendulumGO.transform.rotation = Quaternion.Euler(-90f, 0f, 90f);
        Transform anchor = pendulumGO.transform.Find("AnchorPoint");
        Transform ball = pendulumGO.transform.Find("Ball");
        if (anchor == null || ball == null) { Debug.LogError("Prefab wahadła jest nieprawidłowy!"); return; }
        ball.transform.position = anchor.position + Vector3.down * ropeLength;
        Rigidbody anchorRb = anchor.GetComponent<Rigidbody>();
        if (anchorRb == null) { anchorRb = anchor.gameObject.AddComponent<Rigidbody>(); anchorRb.isKinematic = true; }
        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null) ballRb = ball.gameObject.AddComponent<Rigidbody>();
        ballRb.useGravity = true;
        ballRb.isKinematic = false;
        if (ball.GetComponent<Collider>() == null) ball.gameObject.AddComponent<SphereCollider>();
        HingeJoint joint = ball.GetComponent<HingeJoint>();
        if (joint == null) joint = ball.gameObject.AddComponent<HingeJoint>();
        joint.connectedBody = anchorRb;
        joint.anchor = ball.InverseTransformPoint(anchor.position);
        joint.connectedAnchor = Vector3.zero;
        joint.axis = Vector3.forward;
        
        var visualizer = ball.GetComponent<HingeAxisVisualizer>();
        if (visualizer != null) visualizer.anchorTransform = anchor;
    }

#if UNITY_EDITOR
    [ContextMenu("Spawn Scene Setup")]
    public void SpawnSceneSetup()
    {
        ClearSpawnedObjects();

        for (int i = 0; i < pendulumsToSpawn; i++)
        {
            Vector3 pendulumAnchorPos = basePosition + new Vector3(i * xOffset, 0f, 0f);
            Vector3 tablePos = new Vector3(pendulumAnchorPos.x, 0, pendulumAnchorPos.z);

            // Instantiate table prefab as scene object (editor)
            GameObject tableInstance = Instantiate(tablePrefab) as GameObject;

            // Ustawianie rotacji, potem policz bounds/offset
            tableInstance.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            tableInstance.transform.position = tablePos;

            // użyj unikalnej nazwy zmiennej (aby nie deklarować dwa razy tableCollider)
            Collider tableCol = tableInstance.GetComponent<Collider>();
            if (tableCol != null)
            {
                // podnieś stół tak, aby jego spód dotykał Y=0
                tableInstance.transform.position += Vector3.up * tableCol.bounds.extents.y;
            }

            tableInstance.name = "Table_Setup_" + i;

            // oblicz wysokość blatu (world Y)
            float tableTopY = (tableCol != null) ? tableCol.bounds.max.y : tableInstance.transform.position.y;

            // --- TIMER ---
            GameObject timerInstance = Instantiate(timerPrefab) as GameObject;
            Collider timerCol = timerInstance.GetComponent<Collider>();

            Vector3 timerPos = new Vector3(
                tableInstance.transform.position.x + timerPositionOnTable.x,
                tableTopY,
                tableInstance.transform.position.z + timerPositionOnTable.z
            );

            if (timerCol != null)
            {
                timerPos.y = tableTopY + timerCol.bounds.extents.y + timerPositionOnTable.y;
            }
            else
            {
                timerPos.y = tableTopY + 0.01f + timerPositionOnTable.y;
}

            timerInstance.transform.position = timerPos;
            timerInstance.name = "Timer_" + i;

            // --- RULER ---
            GameObject rulerInstance = Instantiate(rulerPrefab) as GameObject;
            Collider rulerCol = rulerInstance.GetComponent<Collider>();

            

            Vector3 rulerPos = new Vector3(
                tableInstance.transform.position.x + rulerPositionOnTable.x,
                tableTopY,
                tableInstance.transform.position.z + rulerPositionOnTable.z
            );

            if (rulerCol != null)
            {
                rulerPos.y = tableTopY + rulerCol.bounds.extents.y + rulerPositionOnTable.y;
            }
            else
            {
                rulerPos.y = tableTopY + 0.01f + rulerPositionOnTable.y;
            }

            rulerInstance.transform.position = rulerPos;
            rulerInstance.name = "Ruler_" + i;

            // Spawn wahadła
            SpawnPendulum(i, pendulumAnchorPos);
        }

        Debug.Log("✅ Scene setup spawned successfully!");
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
                t.name.StartsWith("Pendulum_"))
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
