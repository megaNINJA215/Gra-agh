using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour 
{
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


        rb.MovePosition(
            rb.position += new Vector3(currentVelocity.x * Time.fixedDeltaTime, 0f, currentVelocity.z * Time.fixedDeltaTime)
        );
    }
}
