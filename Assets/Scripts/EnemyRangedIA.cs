using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public class EnemyRangedAI : MonoBehaviour
{
    [Header("Movimiento y distancia")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float detectionRange = 18f;
    [SerializeField] private float preferredDistance = 9f;
    [SerializeField] private float distanceTolerance = 1.5f;

    [Header("Disparo")]
    [SerializeField] private Projectile enemyProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 1.6f;
    [SerializeField] private float projectileDamage = 15f;

    private Rigidbody rb;
    private Health health;
    private Transform playerTarget;
    private Vector3 moveDirection;
    private float nextFireTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        moveDirection = Vector3.zero;

        if (playerTarget == null || health.IsDead) return;

        Vector3 toPlayer = playerTarget.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > detectionRange) return;

        Vector3 dirToPlayer = toPlayer.normalized;


        Vector3 lookTarget = new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z);
        transform.LookAt(lookTarget);


        if (distance > preferredDistance + distanceTolerance)
        {
            moveDirection = dirToPlayer;
        }
        else if (distance < preferredDistance - distanceTolerance)
        {
            moveDirection = -dirToPlayer;
        }

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            ShootAtPlayer();
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        rb.linearVelocity = new Vector3(
            moveDirection.x * moveSpeed,
            rb.linearVelocity.y,
            moveDirection.z * moveSpeed
        );
    }

    private void ShootAtPlayer()
    {
        if (enemyProjectilePrefab == null || playerTarget == null) return;

        Vector3 spawnOrigin = firePoint != null ? firePoint.position : transform.position + transform.forward;
        Vector3 targetPos = new Vector3(playerTarget.position.x, spawnOrigin.y, playerTarget.position.z);
        Vector3 direction = (targetPos - spawnOrigin).normalized;

        if (direction.sqrMagnitude < 0.001f) return;

        Projectile bullet = Instantiate(enemyProjectilePrefab, spawnOrigin, Quaternion.LookRotation(direction));
        bullet.Initialize(direction, projectileDamage, gameObject);
    }

    private void HandleDeath()
    {
        rb.linearVelocity = Vector3.zero;
        enabled = false;
    }
}
