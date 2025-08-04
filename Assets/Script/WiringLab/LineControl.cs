using UnityEngine;

public class LineControl : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Transform[] points;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    public void SetUpLine(Transform[] points)
    {
        lineRenderer.positionCount = points.Length; 
        this.points = points;
    }

    private void Update()
    {
        if (points == null || lineRenderer == null)
            return;

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] != null)
            {
                lineRenderer.SetPosition(i, points[i].position);
            }
        }
    }

}
