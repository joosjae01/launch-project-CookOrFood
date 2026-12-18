using UnityEngine;

public class ConstantSizeUI : MonoBehaviour
{
    [SerializeField] private float fixedScale = 5;
    
    /*
     *public class ConstantSizeUI : MonoBehaviour
{
    [Tooltip("화면에서 유지할 기본 크기 배율입니다. 인스펙터에서 조절하세요.")]
    public float fixedScale = 0.005f; 

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera == null) return;

        // 1. 카메라에서 UI까지의 거리 계산 (카메라 정면 방향 기준 투영 거리)
        Plane plane = new Plane(mainCamera.transform.forward, mainCamera.transform.position);
        float distance = plane.GetDistanceToPoint(transform.position);

        // 2. 거리에 비례해 스케일 조정 (카메라 뒤에 있을 때는 0 처리)
        if (distance > 0)
        {
            transform.localScale = Vector3.one * (distance * fixedScale);
        }
        else
        {
            transform.localScale = Vector3.zero;
        }

        // 3. UI가 항상 카메라를 정면으로 바라보게 회전 (빌보드 효과 - 선택 사항)
        transform.rotation = mainCamera.transform.rotation;
    }
}
     *
     * 
     */
}
