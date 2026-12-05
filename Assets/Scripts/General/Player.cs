using UnityEngine;

public class Player : MonoBehaviour {
    private Rigidbody2D rb;
    private Vector2 direction;
    private Vector2 currentVelocity = Vector2.zero;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float acceleration = 32f;
    [SerializeField] private float deceleration = 24f;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        direction = UserInput.Instance.Movement.ReadValue<Vector2>();
    }

    private void FixedUpdate() {
        Vector2 targetVelocity = direction * moveSpeed;

        float speedChange = direction.magnitude > 0.01f
            ? acceleration
            : deceleration;

        currentVelocity = Vector2.MoveTowards(
            currentVelocity,
            targetVelocity,
            speedChange * Time.fixedDeltaTime
        );

        rb.MovePosition(
            rb.position + currentVelocity * Time.fixedDeltaTime
        );
    }
}
