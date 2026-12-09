using UnityEngine;
using UnityEngine.UI;

public class PlayerExpBarController : MonoBehaviour
{
    [SerializeField] private Image _fillBar; // 채우는 이미지
    [SerializeField] private TMPro.TextMeshProUGUI _levelText; // 레벨 문자열
    
    private PlayerData _playerData;

    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
        _playerData.CurrentExp.AddListener(RefreshFillBar);
        _playerData.CurrentLevel.AddListener(RefreshLevelText);
        RefreshFillBar(_playerData.CurrentExp.Value);
        RefreshLevelText(_playerData.CurrentLevel.Value);
    }

    private void RefreshFillBar(float value)
    {
        _fillBar.fillAmount = value / 100.0f;
    }

    private void RefreshLevelText(int value)
    {
        Debug.Log($"플레이어 레벨 받음 : {value}");
        _levelText.text = $"레벨 {value}";
    }
}
