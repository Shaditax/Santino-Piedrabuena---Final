using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float movementSpeed = 6f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = GetCameraRelativeDirection(horizontalInput, verticalInput);

        rb.linearVelocity = new Vector3(
            moveDirection.x * movementSpeed,
            rb.linearVelocity.y,
            moveDirection.z * movementSpeed
        );

        LookAtMouse();
    }

    private Vector3 GetCameraRelativeDirection(float horizontal, float vertical)
    {
        Transform cam = Camera.main.transform;

        Vector3 camForward = cam.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cam.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 direction = (camRight * horizontal) + (camForward * vertical);
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        return direction;
    }

    private void LookAtMouse()
    {
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(mouseRay, out float hitDist))
        {
            Vector3 hitPoint = mouseRay.GetPoint(hitDist);
            hitPoint.y = transform.position.y;
            transform.LookAt(hitPoint);
        }
    }

}
