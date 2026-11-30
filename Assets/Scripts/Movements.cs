using UnityEngine;

public class BezierEnemyMovement : MonoBehaviour
{
    public BezierPath path;
    public float speed = 0.2f;
    private float t = 0f;

    void Update()
    {
        t += speed * Time.deltaTime;

        if (t >= 1f)
        {
            t = 1f;
        }

        transform.position = path.GetPoint(t);

        if (t >= 1f)
        {
            ReachTarget();
        }

    }

    void ReachTarget()
    {
        PlayerHP health = path.targetPoint.GetComponentInParent<PlayerHP>();

        if (health != null)
        {
            health.TakeDamage(10);
        }
        Destroy(gameObject);
    }
}
