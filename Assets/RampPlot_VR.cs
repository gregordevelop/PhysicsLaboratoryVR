using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;

public class RampPlot_VR : MonoBehaviour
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
    public Color avgLine = Color.yellow;
    public Color errorBar = Color.blue;

    [Header("VR Napisy 3D")]
    public TMP_FontAsset fontAsset;
    public float textHeightMeters = 0.06f;
    public float zOffsetMeters = 0.03f;
    public Transform labelParent;

    private Texture2D tex;
    private readonly List<TextMeshPro> labels = new();

    private Vector3 bl, br, tl, tr;

    // Marginesy jak w SpringPlot
    private readonly int leftMargin = 280;
    private readonly int rightMargin = 360;
    private readonly int bottomMargin = 120;
    private readonly int topMargin = 80;

    void Awake()
    {
        tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        graphImage.texture = tex;
    }

    // Format liczb osi
    string TickStr(float v)
    {
        string s = v.ToString("0.00", CultureInfo.InvariantCulture);
        s = s.TrimEnd('0').TrimEnd('.');
        return s.Length == 0 ? "0" : s;
    }

    // GŁÓWNA FUNKCJA
    public void PlotFromData(List<float> s, List<float[]> t)
    {
        if (s == null || t == null || s.Count == 0)
        {
            Debug.LogWarning("⚠️ Brak danych do wykresu RampPlot!");
            return;
        }

        ClearLabels();
        ClearTexture(bg);

        // Obliczamy średnie czasy i odchylenia standardowe
        List<float> times = new();
        List<float> stdTimes = new();

        foreach (var arr in t)
        {
            float mean = arr.Average();
            float std = Mathf.Sqrt(arr.Select(v => (v - mean) * (v - mean)).Average());
            times.Add(mean);
            stdTimes.Add(std);
        }

        // Obliczenia przyspieszeń z si i ti (od początku ruchu)
        List<float> aSeg = new();
        List<float> aErr = new();

        for (int i = 0; i < s.Count; i++)
        {
            float si = s[i];
            float ti = times[i];

            float a = 2f * si / Mathf.Max(1e-6f, ti * ti);
            aSeg.Add(a);

            float relErr = 2f * stdTimes[i] / Mathf.Max(1e-6f, ti); // Δa/a ≈ 2 Δt / t
            aErr.Add(a * relErr);
        }

        float aMean = aSeg.Average();

        // WYZNACZAMY POLE RYSOWANIA
        Rect plot = new Rect(
            leftMargin,
            bottomMargin,
            textureWidth - leftMargin - rightMargin,
            textureHeight - bottomMargin - topMargin
        );

        // Zakres osi
        float minX = 1f;
        float maxX = aSeg.Count;

        float minY = Mathf.Floor((aSeg.Min() - aErr.Max()) * 10f) / 10f;
        float maxY = Mathf.Ceil((aSeg.Max() + aErr.Max()) * 10f) / 10f;

        float delta = maxY - minY;
        float stepY =
            delta <= 0.2f ? 0.05f :
            delta <= 0.5f ? 0.1f :
            delta <= 2f ? 0.25f : 0.5f;

        float stepX = 1f;

        // RYSOWANIE SIATKI
        DrawGrid(plot, minX, maxX, minY, maxY, stepX, stepY);

        // PUNKTY i SŁUPKI BŁĘDÓW
        for (int i = 0; i < aSeg.Count; i++)
        {
            float x = i + 1;

            int px = Mathf.RoundToInt(plot.x + (x - minX) / (maxX - minX) * plot.width);
            int py = Mathf.RoundToInt(plot.y + (aSeg[i] - minY) / (maxY - minY) * plot.height);

            DrawDot(px, py, point, 3);

            int dy = Mathf.RoundToInt(aErr[i] / (maxY - minY) * plot.height);
            DrawLine(px, py - dy, px, py + dy, errorBar);
        }

        // LINIA ŚREDNIEGO a
        int yMean = Mathf.RoundToInt(plot.y + (aMean - minY) / (maxY - minY) * plot.height);
        DrawLine((int)plot.x, yMean, (int)plot.xMax, yMean, avgLine);

        tex.Apply();

        ComputeWorldCorners();
        BuildAxisLabels(plot, minX, maxX, minY, maxY, stepX, stepY, aMean, s);

        SaveGraphScreenshot("wykres_rampa.png");
    }

    //────────────────────────────
    // RYSOWANIE SIATKI
    //────────────────────────────
    void DrawGrid(Rect plot, float minX, float maxX, float minY, float maxY,
                  float stepX, float stepY)
    {
        // pionowe linie
        for (float x = minX; x <= maxX + 1e-4f; x += stepX)
        {
            int gx = Mathf.RoundToInt(plot.x + (x - minX) / (maxX - minX) * plot.width);
            for (int y = (int)plot.y; y < plot.yMax; y++)
                tex.SetPixel(gx, y, grid);

            DrawTick(gx, (int)plot.y, true, 6, axis);
        }

        // poziome linie
        for (float yVal = minY; yVal <= maxY + stepY * 0.5f; yVal += stepY)
        {
            int gy = Mathf.RoundToInt(plot.y + (yVal - minY) / (maxY - minY) * plot.height);
            for (int x = (int)plot.x; x < plot.xMax; x++)
                tex.SetPixel(x, gy, grid);

            DrawTick((int)plot.x, gy, false, 6, axis);
        }

        // osie główne
        for (int x = (int)plot.x; x <= plot.xMax; x++)
            tex.SetPixel(x, (int)plot.y, axis);
        for (int y = (int)plot.y; y <= plot.yMax; y++)
            tex.SetPixel((int)plot.x, y, axis);

        // ramka
        for (int x = (int)plot.x; x <= plot.xMax; x++)
            tex.SetPixel(x, (int)plot.yMax, axis);
        for (int y = (int)plot.y; y <= plot.yMax; y++)
            tex.SetPixel((int)plot.xMax, y, axis);
    }

    //────────────────────────────
    // PIXELE
    //────────────────────────────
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

    void DrawTick(int x, int y, bool vertical, int len, Color c)
    {
        if (vertical)
        {
            for (int dy = -len; dy <= len; dy++)
                tex.SetPixel(x, y + dy, c);
        }
        else
        {
            for (int dx = -len; dx <= len; dx++)
                tex.SetPixel(x + dx, y, c);
        }
    }

    //────────────────────────────
    // GEOMETRIA 3D
    //────────────────────────────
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

    //────────────────────────────
    // TWORZENIE NAPISÓW 3D (wersja SpringPlot)
    //────────────────────────────
    TextMeshPro CreateWorldLabel(string text, float heightMeters,
                                 TextAlignmentOptions align = TextAlignmentOptions.Center,
                                 float rotZ = 0f)
    {
        if (labelParent == null)
        {
            var go = new GameObject("VR_Labels");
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

        go2.transform.localScale = Vector3.one * (heightMeters * 1.0f);

        var tmp = go2.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.font = fontAsset ?? TMP_Settings.defaultFontAsset;
        tmp.fontSize = 8f;
        tmp.color = Color.white;
        tmp.alignment = align;
        tmp.enableWordWrapping = false;
        tmp.enableAutoSizing = false;

        if (align == TextAlignmentOptions.Right)
            tmp.rectTransform.pivot = new Vector2(1f, 0.5f);
        else if (align == TextAlignmentOptions.Left)
            tmp.rectTransform.pivot = new Vector2(0f, 0.5f);
        else
            tmp.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        tmp.ForceMeshUpdate();
        tmp.GetComponent<MeshRenderer>().sortingOrder = 4000;

        labels.Add(tmp);
        return tmp;
    }

    void PlaceLabelRightEdgeAt(TextMeshPro lbl, Vector3 worldRightEdge, Vector3 xDir)
    {
        lbl.ForceMeshUpdate();
        float width = lbl.textBounds.size.x * lbl.transform.lossyScale.x;
        lbl.transform.position = worldRightEdge - xDir.normalized * (width / 2f);
    }

    void ClearLabels()
    {
        foreach (var l in labels)
            if (l) Destroy(l.gameObject);
        labels.Clear();
    }

    //────────────────────────────
    // OPISY OSI + LEGENDA
    //────────────────────────────
    void BuildAxisLabels(Rect plot, float minX, float maxX, float minY, float maxY,
                         float stepX, float stepY, float aMean, List<float> s)
    {
        ClearLabels();

        Vector3 xDir = (br - bl).normalized;

        // Tytuł
        var title = CreateWorldLabel("<b>Przyspieszenie na równi – metoda punktów od początku ruchu</b>",
                                     textHeightMeters * 0.9f);
        title.transform.position = PixelToWorld(plot.x + plot.width * 0.5f, plot.yMax + 50f);

        // prawa kolumna
        float rightX = plot.xMax + 40f;
        float rowY = plot.yMax + 5f;

        var eq1 = CreateWorldLabel($"ā = {aMean:F3} m/s²",
            textHeightMeters * 0.75f, TextAlignmentOptions.Left);
        eq1.transform.position = PixelToWorld(rightX, rowY);

        // Legenda jak w SpringPlot
        var legend = CreateWorldLabel(
            "<b>Legenda:</b>\n" +
            "<color=#FF0000>•</color>  Punkty pomiarowe\n" +
            "<color=#0000FF>|</color>  Słupki błędów\n" +
            "<color=#FFFF00>—</color>  Linia średniego ā",
            textHeightMeters * 0.70f, TextAlignmentOptions.Left);
        legend.transform.position = PixelToWorld(rightX, rowY - 90f);

        // opis osi X
        var xlab = CreateWorldLabel("<b>Droga od początku ruchu s [m]</b>", textHeightMeters * 0.9f);
        xlab.transform.position = PixelToWorld(plot.x + plot.width / 2f, plot.y - 65f);

        // opis osi Y
        var ylab = CreateWorldLabel("<b>a [m/s<sup>2</sup>]</b>", textHeightMeters * 0.9f,
                                    TextAlignmentOptions.Center, -90f);
        ylab.transform.position = PixelToWorld(plot.x - 150f, plot.y + plot.height * 0.5f);

        // podpisy segmentów – s1, s2, s3
        for (int i = 0; i < s.Count; i++)
        {
            float x = i + 1;
            float px = plot.x + (x - minX) / (maxX - minX) * plot.width;

            var lbl = CreateWorldLabel($"s = {s[i]:0.00} m",
                                       textHeightMeters * 0.65f);
            lbl.transform.position = PixelToWorld(px, plot.y - 35f);
        }

        // ticki osi Y
        for (float yVal = minY; yVal <= maxY + 1e-6f; yVal += stepY)
        {
            float py = plot.y + (yVal - minY) / (maxY - minY) * plot.height;

            var lbl = CreateWorldLabel(TickStr(yVal),
                                       textHeightMeters * 0.7f,
                                       TextAlignmentOptions.Right);

            Vector3 worldRight = PixelToWorld(plot.x - 25f, py);
            PlaceLabelRightEdgeAt(lbl, worldRight, xDir);
        }
    }

    //────────────────────────────
    // SCREENSHOT
    //────────────────────────────
    public void SaveGraphScreenshot(string fileName)
    {
        StartCoroutine(CaptureScreenshotCoroutine(fileName));
    }

    private System.Collections.IEnumerator CaptureScreenshotCoroutine(string fileName)
    {
        yield return new WaitForEndOfFrame();

        Texture2D screenTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenTex.Apply();

        string filePath = System.IO.Path.Combine(Application.persistentDataPath, fileName);
        System.IO.File.WriteAllBytes(filePath, screenTex.EncodeToPNG());

        Debug.Log($"📸 Screenshot zapisany: {filePath}");

        Destroy(screenTex);
    }
}
