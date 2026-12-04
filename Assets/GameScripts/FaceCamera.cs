using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Camera _camera;

    void LateUpdate()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
            if (_camera == null) return;
        }

        Vector3 awayFromCamera = transform.position - _camera.transform.position;
        transform.rotation = Quaternion.LookRotation(awayFromCamera, Vector3.up);
    }
}