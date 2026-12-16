using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [Header("Persecución")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float stoppingDistance = 0.8f;

    [Header("Daño por contacto")]
    [SerializeField] private float contactDamage = 15f;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private bool destroySelfOnContact = false;

    private Rigidbody rb;
    private Health health;
    private Transform playerTarget;
    private Vector3 moveDirection;
    private float nextDamageTime;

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

        if (distance <= detectionRange && distance > stoppingDistance)
        {
            moveDirection = toPlayer.normalized;


            Vector3 lookTarget = new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z);
            transform.LookAt(lookTarget);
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

    private void OnCollisionStay(Collision collision)
    {
        TryDealContactDamage(collision.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        TryDealContactDamage(other.gameObject);
    }

    private void TryDealContactDamage(GameObject otherObject)
    {
        if (health.IsDead || Time.time < nextDamageTime) return;

   
        if (!otherObject.CompareTag("Player")) return;

        Health targetHealth = otherObject.GetComponentInParent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(contactDamage);
            nextDamageTime = Time.time + damageCooldown;

            if (destroySelfOnContact)
            {
                health.TakeDamage(health.MaxHealth);
            }
        }
    }

    private void HandleDeath()
    {
        
        rb.linearVelocity = Vector3.zero;
        enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
