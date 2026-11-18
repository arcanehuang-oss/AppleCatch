using UnityEngine;
using UnityEngine.UIElements;

public enum UIFillMethod
{
    Horizontal,
    Vertical,
    Radial360
}

[UxmlElement]
public partial class FilledImageElement : VisualElement
{
    /* 利用 [UxmlElement] 讓自定義的 VisualElement 子類別成為在 UXML 和 UI Builder 中都可用的自訂組件 */

    private Texture2D _texture;
    private UIFillMethod _fillMethod = UIFillMethod.Horizontal;
    private float _fillAmount = 1f;
    private Color _tintColor = Color.white;

    // 預先配置陣列以減少 GC（Radial360 最多 6 個邊界點）
    private readonly Vector2[] _radialPoints = new Vector2[6];

    [UxmlAttribute]
    public Texture2D Texture
    {
        get => _texture;
        set { _texture = value; MarkDirtyRepaint(); }
    }

    [UxmlAttribute]
    public UIFillMethod FillMethod
    {
        get => _fillMethod;
        set { _fillMethod = value; MarkDirtyRepaint(); }
    }

    [UxmlAttribute]
    public float FillAmount
    {
        get => _fillAmount;
        set { _fillAmount = Mathf.Clamp01(value); MarkDirtyRepaint(); }
    }

    [UxmlAttribute]
    public Color TintColor
    {
        get => _tintColor;
        set { _tintColor = value; MarkDirtyRepaint(); }
    }

    public FilledImageElement()
    {
        generateVisualContent += OnGenerateVisualContent;
    }

    private void OnGenerateVisualContent(MeshGenerationContext mgc)
    {
        if (_texture == null || _fillAmount <= 0.0001f) return;

        Rect rect = contentRect;
        if (rect.width < 0.01f || rect.height < 0.01f) return;

        switch (_fillMethod)
        {
            case UIFillMethod.Horizontal:
                DrawHorizontal(mgc, rect);
                break;
            case UIFillMethod.Vertical:
                DrawVertical(mgc, rect);
                break;
            case UIFillMethod.Radial360:
                DrawRadial360(mgc, rect);
                break;
        }
    }

    private void DrawHorizontal(MeshGenerationContext mgc, Rect rect)
    {
        MeshWriteData mwd = mgc.Allocate(4, 6, _texture);

        float xMax = rect.xMin + rect.width * _fillAmount;
        float uMax = _fillAmount;

        // UI Toolkit 本地座標原點在左上角（+Y 向下），三角形需為順時針繞序
        mwd.SetNextVertex(MakeVertex(rect.xMin, rect.yMax, 0f, 0f));
        mwd.SetNextVertex(MakeVertex(rect.xMin, rect.yMin, 0f, 1f));
        mwd.SetNextVertex(MakeVertex(xMax, rect.yMin, uMax, 1f));
        mwd.SetNextVertex(MakeVertex(xMax, rect.yMax, uMax, 0f));

        SetQuadIndices(mwd);
    }

    private void DrawVertical(MeshGenerationContext mgc, Rect rect)
    {
        MeshWriteData mwd = mgc.Allocate(4, 6, _texture);

        // 由下往上填充（同 uGUI Origin = Bottom）
        float yTop = rect.yMax - rect.height * _fillAmount;
        float vTop = _fillAmount;

        mwd.SetNextVertex(MakeVertex(rect.xMin, rect.yMax, 0f, 0f));
        mwd.SetNextVertex(MakeVertex(rect.xMin, yTop, 0f, vTop));
        mwd.SetNextVertex(MakeVertex(rect.xMax, yTop, 1f, vTop));
        mwd.SetNextVertex(MakeVertex(rect.xMax, rect.yMax, 1f, 0f));

        SetQuadIndices(mwd);
    }

    private void DrawRadial360(MeshGenerationContext mgc, Rect rect)
    {
        // 在正規化空間 [-1, 1] 計算從正上方順時針旋轉的射線與矩形邊界的交點
        int pCount = 0;
        _radialPoints[pCount++] = new Vector2(0f, -1f); // 12點鐘起點

        if (_fillAmount > 0.125f) _radialPoints[pCount++] = new Vector2(1f, -1f);  // 右上角 (45°)
        if (_fillAmount > 0.375f) _radialPoints[pCount++] = new Vector2(1f, 1f);   // 右下角 (135°)
        if (_fillAmount > 0.625f) _radialPoints[pCount++] = new Vector2(-1f, 1f);  // 左下角 (225°)
        if (_fillAmount > 0.875f) _radialPoints[pCount++] = new Vector2(-1f, -1f); // 左上角 (315°)

        float angle = _fillAmount * Mathf.PI * 2f;
        float dx = Mathf.Sin(angle);
        float dy = -Mathf.Cos(angle);
        float scale = 1f / Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));
        _radialPoints[pCount++] = new Vector2(dx * scale, dy * scale);

        int vertexCount = 1 + pCount;
        int indexCount = (pCount - 1) * 3;

        MeshWriteData mwd = mgc.Allocate(vertexCount, indexCount, _texture);

        // 頂點 0：中心點
        mwd.SetNextVertex(MakeVertex(rect.center.x, rect.center.y, 0.5f, 0.5f));

        float halfW = rect.width * 0.5f;
        float halfH = rect.height * 0.5f;

        for (int i = 0; i < pCount; i++)
        {
            Vector2 norm = _radialPoints[i];
            float px = rect.center.x + norm.x * halfW;
            float py = rect.center.y + norm.y * halfH;
            float u = 0.5f + norm.x * 0.5f;
            float v = 0.5f - norm.y * 0.5f; // UI 座標 Y 向下，UV 的 Y 向上
            mwd.SetNextVertex(MakeVertex(px, py, u, v));
        }

        for (int i = 0; i < pCount - 1; i++)
        {
            mwd.SetNextIndex(0);
            mwd.SetNextIndex((ushort)(i + 1));
            mwd.SetNextIndex((ushort)(i + 2));
        }
    }

    private Vertex MakeVertex(float x, float y, float u, float v)
    {
        return new Vertex
        {
            position = new Vector3(x, y, Vertex.nearZ),
            tint = _tintColor,
            uv = new Vector2(u, v)
        };
    }

    private static void SetQuadIndices(MeshWriteData mwd)
    {
        mwd.SetNextIndex(0);
        mwd.SetNextIndex(1);
        mwd.SetNextIndex(2);
        mwd.SetNextIndex(2);
        mwd.SetNextIndex(3);
        mwd.SetNextIndex(0);
    }
}