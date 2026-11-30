using UnityEngine;

public class Turrent1Noot : MonoBehaviour
{
    [SerializeField] private float range = 8f;
    [SerializeField] private float coneAngle = 45f;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private int conePoints = 20;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 1f;

    private float fireTimer;

    void Update()
    {
        DrawCone();

        BezierEnemyMovement target = FindEnemy();

        if (target != null)
        {
            fireTimer += Time.deltaTime;

            if (fireTimer >= fireRate)
            {
                Shoot(target.transform);
                fireTimer = 0f;
            }
        }
        else
        {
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
            if (!IsInCone(transform, enemy.transform, range, coneAngle))
                continue;

            Vector3 direction =
                enemy.transform.position - transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    bool IsInCone(
        Transform turret,
        Transform enemy,
        float range,
        float coneAngle)
    {
        Vector3 flatDirection = enemy.position - turret.position;
        flatDirection.y = 0f;

        if (flatDirection.magnitude > range)
            return false;

        float pAngle = Mathf.Atan2(flatDirection.x, flatDirection.z) * Mathf.Rad2Deg;

        float tAngle = turret.eulerAngles.y;

        float delta = Mathf.Abs(Mathf.DeltaAngle(tAngle, pAngle));

        return delta <= coneAngle / 2f;
    }

    void DrawCone()
    {
        if (lineRenderer == null)
            return;

        lineRenderer.positionCount = conePoints + 2;

        Vector3 origin = transform.position;
        origin.y += 0.05f;

        lineRenderer.SetPosition(0, origin);

        for (int i = 0; i <= conePoints; i++)
        {
            float angle = -coneAngle / 2f + (coneAngle / conePoints) * i;

            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * transform.forward;

            Vector3 point = origin + direction * range;

            lineRenderer.SetPosition(i + 1, point);
        }

        lineRenderer.SetPosition(conePoints + 1, origin);
    }

    void Shoot(Transform target)
    {
        if (bulletPrefab == null || firePoint == null || target == null)
            return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetTarget(target);
        }
    }
}
