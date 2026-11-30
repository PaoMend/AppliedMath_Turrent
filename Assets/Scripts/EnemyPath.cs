using UnityEngine;

public class BezierPath : MonoBehaviour
{
    public enum PathType
    {
        Quadratic,
        Cubic
    }

    public PathType pathType;
    public Transform startPoint;
    public Transform controlPoint1;
    public Transform controlPoint2;
    public Transform targetPoint;

    public Vector3 GetPoint(float t)
    {
        float oneMinusT = 1f - t;

        if (pathType == PathType.Quadratic)
        {
            return
                oneMinusT * oneMinusT * startPoint.position + 2f * oneMinusT * t * controlPoint1.position + t * t * targetPoint.position;
        }
        else
        {
            return
                oneMinusT * oneMinusT * oneMinusT * startPoint.position + 3f * oneMinusT * oneMinusT * t * controlPoint1.position +3f * oneMinusT * t * t * controlPoint2.position + t * t * t * targetPoint.position;
        }
    }
}
