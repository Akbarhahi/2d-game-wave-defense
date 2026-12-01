using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float maxLifetime = 3f;

    private EnemyController target;
    private int damage;

    public void Initialize(EnemyController targetEnemy, int projectileDamage)
    {
        target = targetEnemy;
        damage = projectileDamage;
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        // Hancurkan peluru jika target sudah mati duluan
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Arahkan dan gerakkan peluru menuju musuh
        Vector2 direction = (target.transform.position - transform.position).normalized;
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Cek jika peluru sudah mengenai target
        if (Vector2.Distance(transform.position, target.transform.position) <= 0.25f)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}