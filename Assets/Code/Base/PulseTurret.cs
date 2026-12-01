using UnityEngine;

public class PulseTurret : MonoBehaviour
{
    [Header("Statistik Pulse Turret")]
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float fireRate = 2f; // 2 tembakan per detik
    [SerializeField] private int damage = 12;

    [Header("Referensi Tembakan")]
    [SerializeField] private Transform firePoint; // Titik keluarnya peluru
    [SerializeField] private Projectile projectilePrefab;

    private EnemyController currentTarget;
    private float fireCooldown = 0f;

    private void Update()
    {
        fireCooldown -= Time.deltaTime;

        FindNearestEnemy();

        if (currentTarget != null && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    private void FindNearestEnemy()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        float shortestDistance = Mathf.Infinity;
        EnemyController nearestEnemy = null;

        foreach (EnemyController enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance <= attackRange && distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        currentTarget = nearestEnemy;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || currentTarget == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        spawnPos.z = 0f;

        Projectile proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        proj.Initialize(currentTarget, damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}