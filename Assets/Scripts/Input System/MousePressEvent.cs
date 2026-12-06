using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MousePressEvent : MonoBehaviour {
    [SerializeField] private UnityEvent LeftClickPressed;
    [SerializeField] private UnityEvent RightClickPressed;
    [SerializeField] private Collider reference_object;

    float raycast_distance = 99f;
    RaycastHit[] hit_result = new RaycastHit[1];

    private void OnEnable() {
        UserInput.Instance.MouseClick.performed += PressedLeftMouseButton;
        UserInput.Instance.RightMouseClick.performed += PressedRightMouseButton;
    }

    private void OnDisable() {
        UserInput.Instance.MouseClick.performed -= PressedLeftMouseButton;
        UserInput.Instance.RightMouseClick.performed += PressedRightMouseButton;
    }

    private void PressedLeftMouseButton(InputAction.CallbackContext context) {
        Vector2 mouse_position = UserInput.Instance.MousePosition.ReadValue<Vector2>();
        int amount_hit = Physics.RaycastNonAlloc(Camera.main.ScreenPointToRay(UserInput.Instance.MousePosition.ReadValue<Vector2>()), hit_result, raycast_distance);

        if (amount_hit > 0 && hit_result[0].collider == reference_object) {
            // Debug.Log("Pressed " + hit_result[0].transform.gameObject.name);
            LeftClickPressed?.Invoke();
        }
    }

    private void PressedRightMouseButton(InputAction.CallbackContext context) {
        Vector2 mouse_position = UserInput.Instance.MousePosition.ReadValue<Vector2>();
        Vector2 position_to_check = Camera.main.ScreenToWorldPoint(mouse_position);

        int amount_hit = Physics.RaycastNonAlloc(Camera.main.ScreenPointToRay(UserInput.Instance.MousePosition.ReadValue<Vector2>()), hit_result, raycast_distance);

        if (amount_hit > 0 && hit_result[0].collider == reference_object) {
            // Debug.Log("Pressed " + hit_result[0].transform.gameObject.name);
            RightClickPressed?.Invoke();
        }
    }
}