using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class CurvedUILine : Graphic
{
    public RectTransform pointA;
    public RectTransform pointB;
    [SerializeField] private float x = 0f; // Curve direction X
    [SerializeField] private float y = 1f; // Curve direction Y
    [SerializeField] private float curveAmount = 50f;
    [SerializeField] private float thickness = 5f;
    [SerializeField] private int segments = 20;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (pointA == null || pointB == null) return;

        Vector2 start = WorldToLocal(pointA.position);
        Vector2 end = WorldToLocal(pointB.position);
        Vector2 control = (start + end) / 2 + new Vector2(x, y).normalized * curveAmount;

        Vector2[] points = new Vector2[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            points[i] = CalculateBezierPoint(t, start, control, end);
        }

        for (int i = 0; i < segments; i++)
        {
            Vector2 dir = (points[i + 1] - points[i]).normalized;
            Vector2 normal = new Vector2(-dir.y, dir.x) * thickness / 2;

            int idx = vh.currentVertCount;

            vh.AddVert(points[i] + normal, color, Vector2.zero);
            vh.AddVert(points[i] - normal, color, Vector2.zero);
            vh.AddVert(points[i + 1] + normal, color, Vector2.zero);
            vh.AddVert(points[i + 1] - normal, color, Vector2.zero);

            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx + 2, idx + 1, idx + 3);
        }
    }

    Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        float u = 1 - t;
        return u * u * p0 + 2 * u * t * p1 + t * t * p2;
    }

    Vector2 WorldToLocal(Vector3 world)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, world, null, out var local);
        return local;
    }

    public void Refresh() => SetVerticesDirty();
}
