using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TextureHandler : MonoBehaviour
{
    private List<GameObject> _transforms = new();
    [SerializeField] private bool update_per_frame = false;


    private void Start() {
        GameObject.FindGameObjectsWithTag("2DTexture", _transforms);

        foreach (GameObject obj in _transforms) {
            Quaternion look_rotation = Camera.main.transform.rotation * Quaternion.Euler(180f, 180f, 180f);
            obj.transform.rotation = look_rotation;
        }
    }

    private void Update() {
        if (!update_per_frame)
            return;

        foreach (GameObject obj in _transforms) {
            Quaternion look_rotation = Camera.main.transform.rotation * Quaternion.Euler(180f, 180f, 180f);
            obj.transform.rotation = look_rotation;
        }
    }
}