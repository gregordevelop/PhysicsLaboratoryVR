using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Collections;
using System.Globalization;

public class PendulumPlot_VR : MonoBehaviour
{
    [Header("UI (tylko obraz)")]
    public RawImage graphImage;

    [Header("Wykres")]
    public int textureWidth = 1500;
    public int textureHeight = 600;
    public Color bg = new(0.05f, 0.05f, 0.05f);
    public Color grid = new(1f, 1f, 1f, 0.15f);
    public Color axis = Color.white;
    public Color point = Color.red;
    public Color regression = Color.yellow;

    [Header("VR Napisy 3D")]
    public TMP_FontAsset fontAsset;
    public float textHeightMeters = 0.06f;
    public float zOffsetMeters = 0.03f;
    public Transform labelParent;

    private Texture2D tex;
    private readonly List<TextMeshPro> labels = new();
    private Vector3 bl, br, tl, tr;

    void Awake()
    {
        if (graphImage == null)
            graphImage = GetComponentInChildren<RawImage>();

        tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        graphImage.texture = tex;
    }

    // ────────────────────────────────────────────────────────────
    // Dane: X = T², Y = 4π²·L → regresja: Y = g·X + b
    // ────────────────────────────────────────────────────────────
    public void PlotFromData(List<float> L, List<float[]> T)
    {
        if (L == null || T == null || L.Count == 0)
        {
            Debug.LogWarning("⚠️ Brak danych do narysowania wykresu VR!");
            return;
        }
        if (graphImage == null)
        {
            Debug.LogError("❌ Brak RawImage do rysowania!");
            return;
        }

        if (graphImage.texture == null)
        {
            tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            graphImage.texture = tex;
        }

        ClearLabels();
        ClearTexture(bg);

        // transformacja danych
        float C = 4f * Mathf.PI * Mathf.PI;

        var X = T.Select(arr =>
        {
            float Tavg = arr.Average();
            return Tavg * Tavg;
        }).ToList();

        var Y = L.Select(len => C * len).ToList();
        int n = X.Count;

        // regresja: nachylenie = g
        float sx = X.Sum();
        float sy = Y.Sum();
        float sxy = X.Zip(Y, (x, y) => x * y).Sum();
        float sx2 = X.Sum(x => x * x);
        float denom = Mathf.Max(1e-8f, n * sx2 - sx * sx);

        float a = (n * sxy - sx * sy) / denom;
        float b = (sy - a * sx) / n;
        float g = a;

        // statystyki regresji
        var Ypred = X.Select(x => a * x + b).ToList();
        var residuals = Y.Zip(Ypred, (y, yp) => y - yp).ToList();

        float SS_res = residuals.Sum(r => r * r);
        float y_mean = Y.Average();
        float SS_tot = Y.Sum(v => (v - y_mean) * (v - y_mean));

        float R2 = 1f - SS_res / Mathf.Max(SS_tot, 1e-8f);

        float Sxx = X.Sum(x => (x - X.Average()) * (x - X.Average()));
        float sigma_a = Mathf.Sqrt(Mathf.Max(SS_res / Mathf.Max(n - 2, 1), 0f) / Mathf.Max(Sxx, 1e-8f));
        float sigma_b = sigma_a * Mathf.Sqrt(sx2 / Mathf.Max(n, 1));

        // zakresy osi
        float minX = Mathf.Max(0f, X.Min());
        float maxX = X.Max();
        float padX = (maxX - minX) * 0.08f + 0.05f;
        minX -= padX;
        maxX += padX;

        float minY = Mathf.Max(0f, Y.Min());
        float maxY = Y.Max();
        float padY = (maxY - minY) * 0.12f + 0.5f;
        minY -= padY;
        maxY += padY;

        Rect plot = new Rect(280, 80, 800 - 360, 600 - 180);


        float stepX = NiceStep(maxX - minX);
        float stepY = NiceStep(maxY - minY);

        // siatka pionowa
        for (float xVal = minX + stepX; xVal <= maxX; xVal += stepX)
        {
            int gx = Mathf.RoundToInt(plot.x + (xVal - minX) / (maxX - minX) * plot.width);
            for (int y = (int)plot.y; y <= plot.yMax; y++)
                tex.SetPixel(gx, y, grid);
        }

        // siatka pozioma
        for (float yVal = minY + stepY; yVal <= maxY; yVal += stepY)
        {
            int gy = Mathf.RoundToInt(plot.y + (yVal - minY) / (maxY - minY) * plot.height);
            for (int x = (int)plot.x; x <= plot.xMax; x++)
                tex.SetPixel(x, gy, grid);
        }

        // osie
        for (int x = (int)plot.x; x <= plot.xMax; x++)
            tex.SetPixel(x, (int)plot.y, axis);

        for (int y = (int)plot.y; y <= plot.yMax; y++)
            tex.SetPixel((int)plot.x, y, axis);

        // punkty (czerwone)
        for (int i = 0; i < n; i++)
        {
            int px = Mathf.RoundToInt(plot.x + (X[i] - minX) / (maxX - minX) * plot.width);
            int py = Mathf.RoundToInt(plot.y + (Y[i] - minY) / (maxY - minY) * plot.height);
            DrawDot(px, py, point, 3);
        }

        // linia regresji
        int lx1 = (int)plot.x;
        int ly1 = (int)(plot.y + (a * minX + b - minY) / (maxY - minY) * plot.height);
        int lx2 = (int)plot.xMax;
        int ly2 = (int)(plot.y + (a * maxX + b - minY) / (maxY - minY) * plot.height);
        DrawLine(lx1, ly1, lx2, ly2, regression);

        tex.Apply();

        ComputeWorldCorners();
        BuildAxisLabelsWorld(plot, minX, maxX, minY, maxY, stepX, stepY,
                             a, b, g, sigma_a, sigma_b, R2);

        SaveGraphScreenshot("wykres_full.png");
    }

    float NiceStep(float range)
    {
        if (range <= 0f) return 1f;
        float raw = range / 6f;
        float pow10 = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(raw)));
        float n = raw / pow10;
        if (n < 1.5f) return 1f * pow10;
        if (n < 3.5f) return 2f * pow10;
        if (n < 7.5f) return 5f * pow10;
        return 10f * pow10;
    }

    public void SaveGraphScreenshot(string fileName = "wykres_full.png")
    {
        StartCoroutine(CaptureScreenshotCoroutine(fileName));
    }

    private IEnumerator CaptureScreenshotCoroutine(string fileName)
    {
        yield return new WaitForEndOfFrame();
        Texture2D screenTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenTex.Apply();
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllBytes(filePath, screenTex.EncodeToPNG());
        Debug.Log($"📸 Screenshot zapisany: {filePath}");
        Destroy(screenTex);
    }

    // ─────────────────────────────────────────────
    // RYSOWANIE
    // ─────────────────────────────────────────────
    void ClearTexture(Color c)
    {
        var arr = new Color32[textureWidth * textureHeight];
        for (int i = 0; i < arr.Length; i++) arr[i] = c;
        tex.SetPixels32(arr);
    }

    void DrawDot(int x, int y, Color c, int s)
    {
        for (int dx = -s; dx <= s; dx++)
            for (int dy = -s; dy <= s; dy++)
            {
                int px = x + dx, py = y + dy;
                if ((uint)px < textureWidth && (uint)py < textureHeight)
                    tex.SetPixel(px, py, c);
            }
    }

    void DrawLine(int x0, int y0, int x1, int y1, Color col)
    {
        int dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            if ((uint)x0 < textureWidth && (uint)y0 < textureHeight)
                tex.SetPixel(x0, y0, col);

            if (x0 == x1 && y0 == y1) break;

            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx) { err += dx; y0 += sy; }
        }
    }

    // ─────────────────────────────────────────────
    // KONWERSJA POZYCJI DO ŚWIATA
    // ─────────────────────────────────────────────
    void ComputeWorldCorners()
    {
        Vector3[] c = new Vector3[4];
        graphImage.rectTransform.GetWorldCorners(c);

        bl = c[0];
        tl = c[1];
        tr = c[2];
        br = c[3];
    }

    Vector3 PixelToWorld(float px, float py)
    {
        float u = Mathf.Clamp01(px / textureWidth);
        float v = Mathf.Clamp01(py / textureHeight);
        Vector3 bottom = Vector3.Lerp(bl, br, u);
        Vector3 top = Vector3.Lerp(tl, tr, u);
        Vector3 onPlane = Vector3.Lerp(bottom, top, v);

        return onPlane + graphImage.rectTransform.forward.normalized * zOffsetMeters;
    }

    // ─────────────────────────────────────────────
    // NAPISY 3D
    // ─────────────────────────────────────────────
    TextMeshPro CreateWorldLabel(string text, float heightMeters,
                                 TextAlignmentOptions align = TextAlignmentOptions.Center,
                                 float rotZ = 0f)
    {
        if (labelParent == null)
        {
            var go = new GameObject("VR_Labels");
            go.transform.SetParent(null, true);
            labelParent = go.transform;
        }

        var go2 = new GameObject("VR_Text");
        go2.transform.SetParent(labelParent, true);
        go2.tag = "VRLabels";

        var fwd = graphImage.rectTransform.forward;
        var up = graphImage.rectTransform.up;

        go2.transform.rotation =
            Quaternion.LookRotation(fwd, up) *
            Quaternion.Euler(0, 0, rotZ);

        go2.transform.localScale = Vector3.one * (heightMeters * 0.5f);

        var tmp = go2.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.font = fontAsset != null ? fontAsset : TMP_Settings.defaultFontAsset;
        tmp.fontSize = 2f;
        tmp.color = Color.white;
        tmp.alignment = align;
        tmp.enableWordWrapping = false;

        tmp.rectTransform.pivot = (align == TextAlignmentOptions.Right)
            ? new Vector2(1f, 0.5f)
            : (align == TextAlignmentOptions.Left)
                ? new Vector2(0f, 0.5f)
                : new Vector2(0.5f, 0.5f);

        tmp.ForceMeshUpdate();
        tmp.GetComponent<MeshRenderer>().sortingOrder = 4000;

        labels.Add(tmp);
        return tmp;
    }

    void PlaceLabelRightEdgeAt(TextMeshPro lbl, Vector3 worldRightEdge, Vector3 xDir)
    {
        if (!lbl) return;

        lbl.ForceMeshUpdate();
        float widthLocal = lbl.textBounds.size.x;
        float halfWidthMeters = 0.5f * widthLocal * lbl.transform.lossyScale.x;

        lbl.transform.position =
            worldRightEdge - xDir.normalized * halfWidthMeters;
    }

    void ClearLabels()
    {
        foreach (var l in labels)
            if (l) Destroy(l.gameObject);
        labels.Clear();
    }

    // ─────────────────────────────────────────────
    // BLOK WYNIKÓW + LEGENDA + OPIS OSI
    // ─────────────────────────────────────────────
    void BuildAxisLabelsWorld(Rect plot, float minX, float maxX,
                              float minY, float maxY,
                              float stepX, float stepY,
                              float a, float b, float g,
                              float sigma_a, float sigma_b, float R2)
    {
        ClearLabels();

        Vector3 xDir = (br - bl).normalized;

        // tytuł
        var title = CreateWorldLabel("<b>4π²·L = g·T²</b>",
                                     textHeightMeters * 1.1f);
        title.transform.position =
            PixelToWorld(plot.x + plot.width * 0.5f,
                         plot.yMax + 50f);

        float rightX = plot.xMax + 40f;
        float rowY = plot.yMax + 10f;
        float gap = 38f;

        // ◼ Wyniki regresji
        var r1 = CreateWorldLabel($"g = {g:F3} ± {sigma_a:F3}  m/s²",
                                  textHeightMeters * 0.75f,
                                  TextAlignmentOptions.Left);
        r1.transform.position = PixelToWorld(rightX, rowY);

        var r2 = CreateWorldLabel($"b = {b:F3} ± {sigma_b:F3}",
                                  textHeightMeters * 0.75f,
                                  TextAlignmentOptions.Left);
        r2.transform.position = PixelToWorld(rightX, rowY - gap);

        var r3 = CreateWorldLabel($"R² = {R2:F4}",
                                  textHeightMeters * 0.75f,
                                  TextAlignmentOptions.Left);
        r3.transform.position = PixelToWorld(rightX, rowY - 2 * gap);

        // ◼ LEGENDA
        float legendY = rowY - 2 * gap - 60f;

        var legend = CreateWorldLabel(
            "<b>Legenda:</b>\n" +
            "<color=#FF0000><b><b>•</b></b></color>  Punkty pomiarowe\n" +
            "<color=#FFFF00>—</color>  Linia regresji (Y = g·T² + b)",
            textHeightMeters * 0.75f,
            TextAlignmentOptions.Left
        );

        legend.transform.position = PixelToWorld(rightX, legendY);


        // podpis osi X
        var xlab = CreateWorldLabel("<b>T<sup>2</sup> [s<sup>2</sup>]</b>",
                                    textHeightMeters * 0.9f);
        xlab.transform.position =
            PixelToWorld(plot.x + plot.width / 2f,
                         plot.y - 65f);

        Vector3[] corners = new Vector3[4];
        graphImage.rectTransform.GetWorldCorners(corners);

        Vector3 worldBL = corners[0]; // bottom-left
        Vector3 worldTL = corners[1]; // top-left
        Vector3 worldTR = corners[2]; // top-right
        Vector3 worldBR = corners[3]; // bottom-right

        Vector3 leftEdgeMid = (worldBL + worldTL) * 0.5f; // środek lewej krawędzi

        var ylab = CreateWorldLabel("<b>4π²·L [m]</b>",
                            textHeightMeters * 0.9f,
                            TextAlignmentOptions.Center,
                            -90f);
        float yLabelX = plot.x - 200f; 
        ylab.transform.position = PixelToWorld(yLabelX, plot.y + plot.height * 0.5f);


        // numery osi X
        int stepsX = Mathf.Max(2, Mathf.RoundToInt((maxX - minX) / stepX));
        for (int i = 0; i <= stepsX; i++)
        {
            float xVal = minX + i * stepX;

            float px = plot.x + (xVal - minX) / (maxX - minX) * plot.width;
            var lbl = CreateWorldLabel(xVal.ToString("0.00", CultureInfo.InvariantCulture),
                                       textHeightMeters * 0.7f);
            lbl.transform.position = PixelToWorld(px, plot.y - 25f);
        }

        // numery osi Y
        int stepsY = Mathf.Max(2, Mathf.RoundToInt((maxY - minY) / stepY));
        float pad = 20f;

        for (int i = 0; i <= stepsY; i++)
        {
            float yVal = minY + i * stepY;
            float py = plot.y + (yVal - minY) / (maxY - minY) * plot.height;

            var lbl = CreateWorldLabel(
                yVal.ToString("0.00", CultureInfo.InvariantCulture),
                textHeightMeters * 0.7f,
                TextAlignmentOptions.Right
            );

            Vector3 rightEdgeWorld = PixelToWorld(plot.x - pad, py);
            PlaceLabelRightEdgeAt(lbl, rightEdgeWorld, xDir);
        }
    }
}
