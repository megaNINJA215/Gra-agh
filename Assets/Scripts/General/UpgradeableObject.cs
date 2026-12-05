using Unity.VisualScripting;
using UnityEngine;

public class UpgradeableObject : MonoBehaviour {
    public UpgradeableObjectData data;

    void Start() {
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        spriteRenderer.sprite = data.sprite;
    }

    public void Clicked() {
        if (!GameData.isDayRunning)
            return;

        if (data.nextUpgrades.Count == 0) {
            Debug.Log("Nie ma żadnych dostępnych ulepszeń");
            return;
        }

        Debug.Log("Kliknięto obiekt");
        Debug.Log("Dostępne ulepszenia: " + data.nextUpgrades.Count);
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.transform.parent.CompareTag("Player")) {

            if (data.nextUpgrades.Count == 0) {
                Debug.Log("Nie ma żadnych dostępnych ulepszeń");
                return;
            }

            Debug.Log("Jesteś w obiekcie");
            Debug.Log("Dostępne ulepszenia: " + data.nextUpgrades.Count);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.transform.parent.CompareTag("Player")) {
            Debug.Log("Wyszedłeś z obiektu");
        }
    }
}
