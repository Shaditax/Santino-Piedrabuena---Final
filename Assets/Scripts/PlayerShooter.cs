using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Configuración de disparo")]
    [SerializeField] private float fireRate = 0.2f; 
    [SerializeField] private float damage = 25f;
    [SerializeField] private bool aimDirectlyAtMousePoint = true;

    private float nextFireTime;

    private void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;

        Vector3 shootDirection = transform.forward;

        if (aimDirectlyAtMousePoint && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.up, firePoint.position);

            if (plane.Raycast(ray, out float distance))
            {
                Vector3 hitPoint = ray.GetPoint(distance);
                Vector3 dirToMouse = hitPoint - firePoint.position;
                dirToMouse.y = 0f;

                if (dirToMouse.sqrMagnitude > 0.001f)
                {
                    shootDirection = dirToMouse.normalized;
                }
            }
        }

        Projectile instance = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
        instance.Initialize(shootDirection, damage, gameObject);
    }
}
