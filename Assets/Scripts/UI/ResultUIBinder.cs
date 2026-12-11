using UnityEngine;

public class ResultUIBinder : MonoBehaviour
{
    [SerializeField] private ResultUIController _controller;
    private PlayerData _playerData;

    private void Start()
    {
        Init();
        BindEvents();
    }
    private void OnDestroy() => UnbindEvents();

    private void BindEvents()
    {
        _playerData.IsDead.AddListener(_controller.SetLoseText);
        StageManager.Instance.OnBossDead += _controller.SetWinText;
    }

    private void UnbindEvents()
    {
        _playerData.IsDead.RemoveListener(_controller.SetLoseText);
        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnBossDead -= _controller.SetWinText;
        }
    }

    private void Init()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
    }
}
