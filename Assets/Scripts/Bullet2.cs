using UnityEngine;

public class Bullet2 : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float hitDistance = 0.5f;

    private Vector3 direction;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;

        BezierEnemyMovement[] enemies = FindObjectsByType<BezierEnemyMovement>(FindObjectsSortMode.None);

        foreach (BezierEnemyMovement enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= hitDistance)
            {
                Destroy(enemy.gameObject);
                Destroy(gameObject);
                return;
            }
        }
    }

    public void SetDirection(Vector3 newDirection)
    {
        direction = newDirection.normalized;
    }
}
