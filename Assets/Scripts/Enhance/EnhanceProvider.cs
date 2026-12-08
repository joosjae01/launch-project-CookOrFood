using UnityEngine;

public class EnhanceProvider : MonoBehaviour
{
    [SerializeField] GameObject _roulettePrefab;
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
    }

    private void UnbindEvents()
    {
        _playerData.CurrentLevel.RemoveListener(ActiveRoulette);
    }

    private void ActiveRoulette(int level)
    {
        if (level == 0) return;
        _roulettePrefab.SetActive(true);
    }

    private void RegisterService()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
    }
}
