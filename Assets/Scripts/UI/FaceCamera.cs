using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform _mainCameraTransform;

    void Start()
    {
        if (Camera.main != null)
        {
            _mainCameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (_mainCameraTransform != null)
        {
            transform.LookAt(transform.position + _mainCameraTransform.forward);
        }
    }
}