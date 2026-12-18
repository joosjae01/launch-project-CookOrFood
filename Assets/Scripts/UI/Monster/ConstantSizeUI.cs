using UnityEngine;

public class ConstantSizeUI : MonoBehaviour
{
    [SerializeField] private float _fixedScale;

    private Camera _mainCamera;

    void Start()
    {
        _mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (_mainCamera == null) return;
        
        Plane plane = new Plane(_mainCamera.transform.forward, _mainCamera.transform.position);
        float distance = plane.GetDistanceToPoint(transform.position);
        
        transform.localScale = Vector3.one * (distance * _fixedScale);
        
        transform.forward = Vector3.back;
        transform.eulerAngles = new Vector3(-45f, transform.rotation.eulerAngles.y, 0f);
    }
}
