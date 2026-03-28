using UnityEngine;

public class MeasureObjectSize : MonoBehaviour
{
    void Start()
    {
        MeshRenderer mr = GetComponentInChildren<MeshRenderer>();
        if (mr == null)
        {
            Debug.LogWarning("❌ Brak MeshRenderera w tym obiekcie!");
            return;
        }

        Vector3 size = mr.bounds.size; // rozmiar w metrach (bo 1 jednostka = 1 m)
        float lengthCm = size.x * 100f;
        float widthCm = size.z * 100f;
        float heightCm = size.y * 100f;

        Debug.Log($"📏 Rozmiar obiektu: {size.x:F3} m × {size.y:F3} m × {size.z:F3} m");
        Debug.Log($"➡️ W centymetrach: {lengthCm:F1} cm × {heightCm:F1} cm × {widthCm:F1} cm");
    }
}