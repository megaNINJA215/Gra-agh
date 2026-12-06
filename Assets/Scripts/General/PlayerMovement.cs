using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    [SerializeField] private Rigidbody rb;
    private Vector2 direction;
    private Vector3 currentVelocity = Vector3.zero;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float acceleration = 32f;
    [SerializeField] private float deceleration = 24f;

    void Update() {
        direction = UserInput.Instance.Movement.ReadValue<Vector2>();
    }

    private void FixedUpdate() {
        Vector3 targetVelocity = new Vector3(direction.x * moveSpeed, 0f, direction.y * moveSpeed);

        float speedChange = direction.magnitude > 0.01f
            ? acceleration
            : deceleration;

        currentVelocity = Vector3.MoveTowards(
            currentVelocity,
            targetVelocity,
            speedChange * Time.fixedDeltaTime
        );

        if (Physics.SphereCast(
            transform.position,
            0.25f,
            currentVelocity,
            out RaycastHit hit,
            0.05f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore)) {
            currentVelocity = Vector3.ProjectOnPlane(
                currentVelocity,
                hit.normal
            );
        }

        rb.AddForce(currentVelocity - rb.linearVelocity, ForceMode.VelocityChange);
    }
}
