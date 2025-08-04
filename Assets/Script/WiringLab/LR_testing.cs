using UnityEngine;

public class LR_testing : MonoBehaviour
{
    [System.Serializable]
    public class LineData
    {
        public LineControl line;
        public Transform[] points;
    }

    [SerializeField] private LineData[] lines;

    private void Start()
    {
        foreach (LineData lineData in lines)
        {
            if (lineData.line != null && lineData.points.Length > 0)
            {
                lineData.line.SetUpLine(lineData.points);
            }
        }
    }
}