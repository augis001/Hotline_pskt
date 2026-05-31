using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyType { Melee, Ranged }

    [Header("Enemy Settings")]
    public EnemyType type;
    public float attackRange = 2f;
    public float shootingRange = 10f;
    public float attackCooldown = 1.5f;

    [Header("Detection Settings")]
    public float detectionRange = 15f;
    private bool hasAggro = false;

    [Header("Ranged Weapons")]
    public GameObject bulletPrefab;
    public Transform enemyFirePoint;

    [Header("Death Settings")]
    public GameObject deadBodyPrefab;

    private Transform player;
    private NavMeshAgent agent;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (!hasAggro)
        {
            if (distanceToPlayer <= detectionRange)
            {
                Vector3 rayStart = transform.position + Vector3.up;
                Vector3 rayDirection = (player.position - transform.position).normalized;
                RaycastHit hit;

                if (Physics.Raycast(rayStart, rayDirection, out hit, detectionRange))
                {
                    if (hit.collider.CompareTag("Player"))
                    {
                        hasAggro = true;
                    }
                }
            }
            return;
        }

        if (type == EnemyType.Melee)
        {
            agent.SetDestination(player.position);

            if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                Attack();
            }
        }
        else if (type == EnemyType.Ranged)
        {
            if (distanceToPlayer > shootingRange)
            {
                agent.SetDestination(player.position);
            }
            else
            {
                agent.SetDestination(transform.position);

                Vector3 direction = (player.position - transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

                if (Time.time >= nextAttackTime)
                {
                    Attack();
                }
            }
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (type == EnemyType.Melee)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange)
            {
                Health health = player.GetComponent<Health>();
                if (health != null)
                {
                    health.TakeDamage(1);
                }
            }
        }
        else if (type == EnemyType.Ranged)
        {
            if (bulletPrefab != null && enemyFirePoint != null)
            {
                Instantiate(bulletPrefab, enemyFirePoint.position, transform.rotation);
            }
        }
    }

    public void Die()
    {
        Instantiate(deadBodyPrefab, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}