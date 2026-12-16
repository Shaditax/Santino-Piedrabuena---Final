using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 22f;
        [SerializeField] private float damage = 25f;
        [SerializeField] private float lifeTime = 3f;
        [SerializeField] private LayerMask hitLayers = ~0;

        private Rigidbody rb;
        private GameObject owner;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            Destroy(gameObject, lifeTime);
        }

        public void Initialize(Vector3 direction, float customDamage, GameObject projectileOwner)
        {
            damage = customDamage;
            owner = projectileOwner;

            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                transform.forward = direction.normalized;
                rb.linearVelocity = transform.forward * speed;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
           
            if (owner != null && (other.gameObject == owner || other.transform.IsChildOf(owner.transform)))
            {
                return;
            }

           
            if (((1 << other.gameObject.layer) & hitLayers) == 0)
            {
                return;
            }

            
            Health targetHealth = other.GetComponentInParent<Health>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
