using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class RampSpawnerSingle : MonoBehaviour
{
    [Header("Prefaby (opcjonalne)")]
    public GameObject ballPrefab;
    public GameObject rulerPrefab;
    public GameObject timerPrefab;
    public GameObject protractorPrefab;

    [Header("USTAWIENIA STOŁU")]
    public bool generateTable = true;
    public Vector3 tablePosition = new Vector3(0, 0.75f, 0);
    public Vector3 tableSize = new Vector3(2.5f, 0.1f, 1.2f);
    public Color tableColor = new Color(0.6f, 0.4f, 0.3f);

    [Header("USTAWIENIA RAMPY")]
    public float rampLength = 2.0f;
    public float rampWidth = 0.5f;
    public float rampThickness = 0.05f;
    public float rampAngle = 20f;
    public Vector3 rampOffset = new Vector3(0f, 0.01f, -0.3f);
    public Color rampColor = new Color(0.85f, 0.85f, 0.85f);

    [Header("TOR (prowadnice)")]
    public bool addTrack = true;
    public float trackWidth = 0.08f;
    public float trackHeight = 0.02f;
    public float trackSpacing = 0.12f;
    public Color trackColor = new Color(0.6f, 0.6f, 0.6f);

    [Header("PUNKTY POMIAROWE")]
    public bool addMeasurementPoints = true;
    public int pointsCount = 3;
    public Vector3 pointSize = new Vector3(0.45f, 0.005f, 0.02f);
    public Color[] pointColors = { Color.yellow, Color.green, Color.red };

    [Header("BELKA ZA RAMPĄ (ZATRZYMUJĄCA KULKĘ)")]
    public bool addEndBarrier = true;
    public Vector3 barrierSize = new Vector3(0.6f, 0.1f, 0.05f);
    public float barrierOffsetZ = 0.3f;
    public Color barrierColor = new Color(0.5f, 0.3f, 0.2f);

    [Header("PRZYRZĄDY NAD RAMPĄ (PÓŁKA)")]
    public Vector3 shelfOffset = new Vector3(0, 0.15f, 0.5f);
    public Vector3 shelfSize = new Vector3(0.75f, 0.02f, 0.5f);
    public Color shelfColor = new Color(0.85f, 0.85f, 0.85f);

    [Header("PRZYRZĄDY NA PÓŁCE")]
    public Vector3 rulerOffset = new Vector3(-0.2f, 0.03f, 0.0f);
    public Vector3 timerOffset = new Vector3(0.2f, 0.03f, 0.0f);
    public Vector3 protractorOffset = new Vector3(0f, 0.03f, -0.15f);

    [Header("KOSZYK NA KULKĘ (OBOK PÓŁKI)")]
    public bool addBallBasket = true;
    public Vector3 basketOffset = new Vector3(0.55f, 0f, 0.05f);
    public float basketRadius = 0.07f;
    public float basketHeight = 0.04f;
    public Color basketColor = new Color(0.8f, 0.8f, 0.8f);

    [Header("KULKA W KOSZYKU")]
    public bool addBallInBasket = true;
    public float basketBallScale = 0.05f;

#if UNITY_EDITOR
    [ContextMenu("Spawn Ramp Scene")]
    public void SpawnScene()
    {
        ClearScene();

        // --- STÓŁ ---
        GameObject table = null;
        float tableTopY = tablePosition.y + (tableSize.y / 2f);

        if (generateTable)
        {
            table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Table";
            table.transform.position = tablePosition;
            table.transform.localScale = tableSize;
            table.GetComponent<Renderer>().material.color = tableColor;

            // 🔹 Przywrócenie Layer = "Table"
            table.layer = LayerMask.NameToLayer("Table");

            Rigidbody rbTable = table.GetComponent<Rigidbody>();
            if (rbTable == null) rbTable = table.AddComponent<Rigidbody>();
            rbTable.isKinematic = true;
            rbTable.useGravity = false;
            rbTable.constraints = RigidbodyConstraints.FreezeAll;
        }

        // --- Pivot rampy ---
        GameObject pivot = new GameObject("RampPivot");
        pivot.transform.position = tablePosition + rampOffset + new Vector3(0, tableSize.y / 2f, 0);
        pivot.transform.rotation = Quaternion.Euler(-rampAngle, 0, 0);

        // --- Rampa ---
        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Ramp";
        ramp.transform.SetParent(pivot.transform, false);
        ramp.transform.localScale = new Vector3(rampWidth, rampThickness, rampLength);
        ramp.transform.localPosition = new Vector3(0, rampThickness / 2f, rampLength / 2f);
        ramp.GetComponent<Renderer>().material.color = rampColor;

        // --- Prowadnice ---
        if (addTrack)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                GameObject track = GameObject.CreatePrimitive(PrimitiveType.Cube);
                track.name = $"Track_{(i == -1 ? "Left" : "Right")}";
                track.transform.SetParent(pivot.transform, false);
                track.transform.localScale = new Vector3(trackWidth, trackHeight, rampLength * 0.98f);
                track.transform.localPosition = new Vector3(i * trackSpacing / 2f, rampThickness + trackHeight / 2f, rampLength / 2f);
                track.GetComponent<Renderer>().material.color = trackColor;
            }
        }

        // --- Punkty pomiarowe ---
        if (addMeasurementPoints)
        {
            for (int i = 0; i < pointsCount; i++)
            {
                float zPos = (rampLength / (pointsCount + 1)) * (i + 1);
                GameObject point = GameObject.CreatePrimitive(PrimitiveType.Cube);
                point.name = $"MeasurementPoint_{i + 1}";
                point.transform.SetParent(pivot.transform, false);
                point.transform.localScale = pointSize;
                point.transform.localPosition = new Vector3(0, rampThickness + 0.001f, zPos);
                var r = point.GetComponent<Renderer>();
                r.material.color = (i < pointColors.Length ? pointColors[i] : Color.white);
                point.GetComponent<Collider>().isTrigger = true;
            }
        }

        // --- Belka za rampą ---
        if (addEndBarrier)
        {
            GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrier.name = "EndBarrier";
            barrier.transform.position = pivot.transform.TransformPoint(new Vector3(0, -rampThickness * 0.5f, -barrierOffsetZ));
            barrier.transform.localScale = barrierSize;
            barrier.GetComponent<Renderer>().material.color = barrierColor;
        }

        // --- PÓŁKA + Pivot ---
        GameObject shelfPivot = new GameObject("ShelfPivot");
        shelfPivot.transform.position = pivot.transform.TransformPoint(shelfOffset);
        shelfPivot.transform.rotation = Quaternion.identity;

        GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shelf.name = "InstrumentShelf";
        shelf.transform.SetParent(shelfPivot.transform, false);
        shelf.transform.localPosition = Vector3.zero;
        shelf.transform.localRotation = Quaternion.identity;
        shelf.transform.localScale = shelfSize;
        shelf.GetComponent<Renderer>().material.color = shelfColor;

        Rigidbody shelfRB = shelf.AddComponent<Rigidbody>();
        shelfRB.isKinematic = true;
        shelfRB.useGravity = false;
        shelfRB.constraints = RigidbodyConstraints.FreezeAll;

        float shelfTop = shelf.transform.position.y + shelf.transform.localScale.y / 2f;

        // --- Przyrządy na półce ---
        if (rulerPrefab != null)
        {
            GameObject ruler = PrefabUtility.InstantiatePrefab(rulerPrefab) as GameObject;
            ruler.name = "Ruler";
            ruler.transform.position = shelf.transform.position + rulerOffset;
            ruler.transform.rotation = Quaternion.identity;
            ruler.transform.SetParent(shelfPivot.transform, true);
        }

        if (timerPrefab != null)
        {
            GameObject timer = PrefabUtility.InstantiatePrefab(timerPrefab) as GameObject;
            timer.name = "Timer";
            timer.transform.position = shelf.transform.position + timerOffset;
            timer.transform.rotation = Quaternion.identity;
            timer.transform.SetParent(shelfPivot.transform, true);
        }

        if (protractorPrefab != null)
        {
            GameObject protractor = PrefabUtility.InstantiatePrefab(protractorPrefab) as GameObject;
            protractor.name = "Protractor";
            protractor.transform.position = shelf.transform.position + protractorOffset;
            protractor.transform.rotation = Quaternion.identity;
            protractor.transform.SetParent(shelfPivot.transform, true);
        }

        // --- Koszyk na kulkę ---
        if (addBallBasket)
        {
            GameObject basket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basket.name = "BallBasket";
            basket.transform.SetParent(shelfPivot.transform, false);
            basket.transform.position = shelf.transform.position + new Vector3(basketOffset.x, basketOffset.y + basketHeight / 2f, basketOffset.z);
            basket.transform.localScale = new Vector3(basketRadius * 2, basketHeight / 2f, basketRadius * 2);
            basket.GetComponent<Renderer>().material.color = basketColor;

            Rigidbody basketRB = basket.AddComponent<Rigidbody>();
            basketRB.isKinematic = true;
            basketRB.useGravity = false;
            basketRB.constraints = RigidbodyConstraints.FreezeAll;

            if (addBallInBasket)
            {
                GameObject ball = (ballPrefab != null)
                    ? PrefabUtility.InstantiatePrefab(ballPrefab) as GameObject
                    : GameObject.CreatePrimitive(PrimitiveType.Sphere);

                ball.name = "BallInBasket";
                ball.transform.position = basket.transform.position + new Vector3(0, basketHeight + basketBallScale * 0.5f, 0);
                ball.transform.SetParent(shelfPivot.transform, true);
                if (ballPrefab == null)
                    ball.transform.localScale = Vector3.one * basketBallScale;

                Rigidbody rbBall = ball.GetComponent<Rigidbody>();
                if (rbBall == null) rbBall = ball.AddComponent<Rigidbody>();
                rbBall.useGravity = true;
                rbBall.mass = 0.05f;
                rbBall.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
        }

        Debug.Log("✅ Rampa, stół, półka, przyrządy, koszyk i kulka ustawione poprawnie!");
    }

    [ContextMenu("Clear Scene")]
public void ClearScene()
{
    string[] targetNames = { "Table", "RampPivot", "EndBarrier", "ShelfPivot" };

    foreach (string name in targetNames)
    {
        var obj = GameObject.Find(name);
        if (obj != null)
        {
            if (!Application.isPlaying)
                DestroyImmediate(obj);
            else
                Destroy(obj);
        }
    }

    Debug.Log("🗑️ Usunięto elementy rampy: Table, RampPivot, EndBarrier, ShelfPivot.");
}
#endif
}
