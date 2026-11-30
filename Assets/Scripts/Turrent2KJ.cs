using UnityEngine;

public class Turrent2KJ : MonoBehaviour
{
    [SerializeField] private float range = 15f;
    [SerializeField] private float sightTolerance = 0.98f;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 1f;
    private float fireTimer;

    void Update()
    {
        DrawSightLine();

        fireTimer += Time.deltaTime;

        BezierEnemyMovement target = FindEnemy();

        if (target != null && fireTimer >= fireRate)
        {
            Shoot(target.transform);
            fireTimer = 0f;
        }
    }

    BezierEnemyMovement FindEnemy()
    {
        BezierEnemyMovement[] enemies = FindObjectsByType<BezierEnemyMovement>(FindObjectsSortMode.None);

        BezierEnemyMovement closestEnemy = null;
        float closestDistance = range;

        foreach (BezierEnemyMovement enemy in enemies)
        {
            Vector3 direction3D = enemy.transform.position - transform.position;
            direction3D.y = 0f;

            float distance = direction3D.magnitude;

            if (distance > range)
                continue;

            direction3D.Normalize();

            Vector3 forward3D = transform.forward;
            forward3D.y = 0f;
            forward3D.Normalize();

            Vector2 forward = new Vector2(forward3D.x, forward3D.z);
            Vector2 toEnemy = new Vector2(direction3D.x, direction3D.z);

            float dot = Vector2.Dot(forward, toEnemy);

            if (dot >= sightTolerance && distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    void Shoot(Transform target)
    {
        if (bulletPrefab == null || firePoint == null || target == null)
            return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetTarget(target);
        }
    }

    void DrawSightLine()
    {
        if (lineRenderer == null) return;

        Vector3 start = transform.position;
        start.y += 0.05f;

        Vector3 end = start + transform.forward * range;

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
    }
}
