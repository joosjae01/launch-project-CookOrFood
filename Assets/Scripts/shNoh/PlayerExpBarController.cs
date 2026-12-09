using UnityEngine;
using UnityEngine.UI;

public class PlayerExpBarController : MonoBehaviour
{
    [SerializeField] private Image _fillBar; // 채우는 이미지
    
    private PlayerData _playerData;

    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
        _playerData.CurrentExp.AddListener(RefreshFillBar);
    }

    private void RefreshFillBar(float value)
    {
        _fillBar.fillAmount = value / 100.0f;
    }
}
