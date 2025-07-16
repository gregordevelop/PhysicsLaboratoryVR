using UnityEngine;

public class PendulumSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject pendulumPrefab;
    public GameObject tablePrefab; 
    public GameObject timerPrefab; 
    public GameObject rulerPrefab; 

    [Header("Spawning Settings")]
    public int pendulumsToSpawn = 5;
    public Vector3 basePosition = new Vector3(4f, 1.977f, -1.7f); // Punkt zawieszenia pierwszego wahadła
    public float xOffset = -2.0f;

    [Header("Pendulum Randomization")]
    private float ropeLengthMin = 0.3f;
    private float ropeLengthMax = 0.7f;
    
    // --- POPRAWIONA SEKCJA ---
    [Header("Positions on Top of the Table")]
    [Tooltip("Lokalna pozycja timera NA BLACIE stołu. Zmień Y, aby dopasować wysokość blatu!")]
    public Vector3 timerPositionOnTable = new Vector3(-0.4f, 1.0f, 0f); // Przykład: Y=1.0 oznacza 1 metr nad podstawą stołu

    [Tooltip("Lokalna pozycja linijki NA BLACIE stołu. Zmień Y, aby dopasować wysokość blatu!")]
    public Vector3 rulerPositionOnTable = new Vector3(0.4f, 1.0f, 0f); // Przykład: Y=1.0 oznacza 1 metr nad podstawą stołu

    void Start()
    {
        for (int i = 0; i < pendulumsToSpawn; i++)
        {
            // 1. Oblicz pozycję zawieszenia wahadła
            Vector3 pendulumAnchorPos = basePosition + new Vector3(i * xOffset, 0f, 0f);

            // 2. Oblicz pozycję stołu (pod wahadłem, na poziomie podłogi Y=0)
            Vector3 tablePos = new Vector3(pendulumAnchorPos.x, 0, pendulumAnchorPos.z);
            
            // 3. Stwórz stół. Użyje on swojej oryginalnej skali z prefabrykatu.
            GameObject tableInstance = Instantiate(tablePrefab, tablePos, Quaternion.identity);
            tableInstance.name = "Table_Setup_" + i;

            // 4. Stwórz timer i linijkę NA STOLE.
            // Pozycja obiektu = pozycja stołu + pozycja NA stole.
            // Skala obiektów jest w 100% oryginalna, taka jak w ich prefabrykatach.
            Vector3 finalTimerPos = tableInstance.transform.position + timerPositionOnTable;
            GameObject timerInstance = Instantiate(timerPrefab, finalTimerPos, Quaternion.identity);
            timerInstance.name = "Timer_" + i;
            
            Vector3 finalRulerPos = tableInstance.transform.position + rulerPositionOnTable;
            GameObject rulerInstance = Instantiate(rulerPrefab, finalRulerPos, Quaternion.identity);
            rulerInstance.name = "Ruler_" + i;

            

            // 5. Stwórz wahadło w punkcie zawieszenia. Jest niezależne od stołu.
            SpawnPendulum(i, pendulumAnchorPos);
        }
    }

    // Usunąłem argument 'parent' z tej funkcji, aby wahadło nie było dzieckiem stołu, co upraszcza sprawę.
    void SpawnPendulum(int index, Vector3 anchorPos)
    {
        float ropeLength = Random.Range(ropeLengthMin, ropeLengthMax);

        GameObject pendulumGO = Instantiate(pendulumPrefab, anchorPos, Quaternion.identity);
        pendulumGO.name = "Pendulum_" + index;
        
        // ... reszta Twojego kodu do tworzenia wahadła jest idealna i pozostaje bez zmian ...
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
        ball.transform.position += ball.right * 0.1f;
        var visualizer = ball.GetComponent<HingeAxisVisualizer>();
        if (visualizer != null) visualizer.anchorTransform = anchor;
    }
}