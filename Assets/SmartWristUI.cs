using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class SmartWristUI : MonoBehaviour
{
    [Header("Nazwy obiektów XR (dopasuj do sceny)")]
    public string leftHandName = "Left Hand";
    public string leftHandAnchorName = "Left Hand Tracked Anchor";
    public string leftControllerName = "Left Controller";

    [Header("Offset względem źródła")]
    public Vector3 offsetPosition = new Vector3(0.0f, 0.07f, -0.08f);
    public Vector3 offsetRotation = new Vector3(30f, 180f, 0f);

    [Header("Widoczność")]
    public bool alwaysVisible = true;
    public float viewAngleThreshold = 45f;
    public float fadeSpeed = 5f;

    private Transform activeSource;
    private Transform handTransform;
    private Transform handAnchorTransform;
    private Transform controllerTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;

        FindSources();
    }

    void LateUpdate()
    {
        // Sprawdź, czy źródła są nadal dostępne
        if (handTransform == null || controllerTransform == null)
            FindSources();

        // 🔹 Wybór aktywnego źródła (ręka > anchor > kontroler)
        if (handTransform != null && handTransform.gameObject.activeInHierarchy)
            activeSource = handTransform;
        else if (handAnchorTransform != null && handAnchorTransform.gameObject.activeInHierarchy)
            activeSource = handAnchorTransform;
        else if (controllerTransform != null && controllerTransform.gameObject.activeInHierarchy)
            activeSource = controllerTransform;

        if (activeSource == null)
            return;

        // 🔹 Aktualizuj pozycję i rotację względem źródła
        transform.position = activeSource.TransformPoint(offsetPosition);
        transform.rotation = activeSource.rotation * Quaternion.Euler(offsetRotation);

        // 🔹 Widoczność panelu
        if (alwaysVisible)
        {
            canvasGroup.alpha = 1f;
            return;
        }

        Vector3 toCamera = (mainCamera.transform.position - activeSource.position).normalized;
        float angle = Vector3.Angle(activeSource.forward, toCamera);
        bool visible = angle < viewAngleThreshold;

        float targetAlpha = visible ? 1f : 0f;
        canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.deltaTime * fadeSpeed);
        canvasGroup.interactable = canvasGroup.alpha > 0.9f;
        canvasGroup.blocksRaycasts = canvasGroup.alpha > 0.9f;
        Canvas.ForceUpdateCanvases();
        Canvas.ForceUpdateCanvases();

    }

    void FindSources()
    {
        handTransform = GameObject.Find(leftHandName)?.transform;
        handAnchorTransform = GameObject.Find(leftHandAnchorName)?.transform;
        controllerTransform = GameObject.Find(leftControllerName)?.transform;

        /*if (handTransform)
            Debug.Log("[SmartWristUI] Połączono z lewą dłonią");
        if (handAnchorTransform)
            Debug.Log("[SmartWristUI] Połączono z anchor dłoni");
        if (controllerTransform)
            Debug.Log("[SmartWristUI] Połączono z kontrolerem");*/
    }


}
