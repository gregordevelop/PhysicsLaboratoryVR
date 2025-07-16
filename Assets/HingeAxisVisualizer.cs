using UnityEngine;

public class HingeAxisVisualizer : MonoBehaviour
{
    public Transform anchorTransform; // ← to dodaj!

    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startWidth = 0.01f;
        lineRenderer.endWidth = 0.01f;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
    }

    void Update()
    {
        if (anchorTransform == null) return;

        Vector3 center = transform.position;
        Vector3 hingeWorldPos = anchorTransform.position;

        lineRenderer.SetPosition(0, center);
        lineRenderer.SetPosition(1, hingeWorldPos);
    }

    void OnDrawGizmos()
    {
        if (anchorTransform == null) return;

        Vector3 center = transform.position;
        Vector3 hingeWorldPos = anchorTransform.position;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(center, hingeWorldPos);
    }
}
