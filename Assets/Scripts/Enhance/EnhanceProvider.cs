using UnityEngine;

public class EnhanceProvider : MonoBehaviour
{
    [Header("레벨업 UI")][SerializeField] GameObject _slot;
    [Header("천사 이벤트 UI")][SerializeField] GameObject _angelEvent;
    [Header("악마 이벤트 Ui")][SerializeField] GameObject _devilEvent;
    

    private PlayerData _playerData;

    private void Start()
    {
        RegisterService();
        BindEvents();
    }
    private void OnDisable() => UnbindEvents();

    private void BindEvents()
    {
        _playerData.CurrentLevel.AddListener(ActiveRoulette);
        StageManager.Instance.OnAngelEntered += ActiveAngelEvent;
        StageManager.Instance.OnDevilEntered += ActiveDevilEvent;
    }

    private void UnbindEvents()
    {
        _playerData.CurrentLevel.RemoveListener(ActiveRoulette);
        StageManager.Instance.OnAngelEntered -= ActiveAngelEvent;
        StageManager.Instance.OnDevilEntered -= ActiveDevilEvent;
    }

    private void ActiveRoulette(int level)
    {
        if (level == 0) return;
        _slot.SetActive(true);
    }

    private void ActiveAngelEvent()
    {
        _angelEvent.SetActive(true);
    }

    private void ActiveDevilEvent()
    {
        _devilEvent.SetActive(true);
    }

    private void RegisterService()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
    }
}
