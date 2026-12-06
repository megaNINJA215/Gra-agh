using UnityEngine;
using System.Collections;
using System;

public class Human : MonoBehaviour {
    private HumanData humanData;
    public SpriteRenderer spriteRenderer;
    private Coroutine movementCoroutine;
    private Vector3 currentTarget;
    public Action<bool> isMovingAction;

    private void Awake() {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(HumanData data) {
        humanData = data;
        spriteRenderer.sprite = data._sprite;
    }

    private IEnumerator MoveCoroutine(Vector3 targetPosition) {
        float duration = Vector2.Distance(transform.position, targetPosition) / humanData.movement_speed;

        isMovingAction?.Invoke(true);

        while (duration > 0f) {
            duration = Vector2.Distance(transform.position, targetPosition) / humanData.movement_speed;

            transform.position = Vector2.MoveTowards(transform.position, targetPosition, humanData.movement_speed * Time.deltaTime);

            yield return null;
        }

        isMovingAction?.Invoke(false);

        transform.position = targetPosition;
        movementCoroutine = null;
    }

    public void MoveTo(Vector3 targetPosition) {
        if (movementCoroutine != null && (currentTarget - targetPosition).sqrMagnitude < 0.01f) {
            return;
        }

        if (movementCoroutine != null) {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }

        currentTarget = targetPosition;

        movementCoroutine = StartCoroutine(
            MoveCoroutine(targetPosition)
        );
    }
}