using UnityEngine;

public class CameraResolution : MonoBehaviour
{
    [SerializeField] private float width, height ;
    private Camera _camera;

    private void Awake()
    {
        CacheComponents();
        SetResolution();
    }

    private void CacheComponents()
    {
        _camera = GetComponent<Camera>();
    }

    private void SetResolution()
    {
        Rect rect = _camera.rect;

        float scaleHeight = ((float)Screen.width / Screen.height) / ((float)width / height);
        float scaleWidth = 1.0f / scaleHeight;
        
        if(scaleHeight < 1)
        {
            rect.height = scaleHeight;
            rect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else
        {
            rect.width = scaleWidth;
            rect.x = (1.0f - scaleWidth) / 2.0f;
        }

        _camera.rect = rect;
    }
}
