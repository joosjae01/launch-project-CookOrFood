using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerData _playerData;
    private Dictionary<PlayerUpdateEnhance, float> _coolDict = new();
    private List<PlayerUpdateEnhance> _coolCache = new();

    public GameObject GameObject { get; }

    private void Awake()
    {
        ServiceLocator.Register<PlayerController>(this);
        ServiceLocator.Register<PlayerData>(_playerData);
    }
    
    private void OnEnable()
    {
        _playerData.CurrentExp.AddListener(LevelUp);
        _playerData.CurrentLevel.AddListener(ClampLevel);
        _playerData.CurrentHealth.AddListener(ClampHealth);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<PlayerController>();
        ServiceLocator.Unregister<PlayerData>();
    }

    private void Update()
    {
        
        foreach(KeyValuePair<PlayerUpdateEnhance, float> pair in _coolDict)
        {
            if(Time.time >= pair.Value)
            {
                pair.Key.Perform(_playerData);
                _coolCache.Add(pair.Key);
            }
        }

        foreach(PlayerUpdateEnhance enhance in _coolCache)
        {
            _coolDict[enhance] = Time.time + enhance.Interval;
        }

        _coolCache.Clear();
    }

    private void OnDisable()
    {
        _playerData.CurrentExp.RemoveListener(LevelUp);
        _playerData.CurrentLevel.RemoveListener(ClampLevel);
        _playerData.CurrentHealth.RemoveListener(ClampHealth);
    }

    private void ClampHealth(int health)
    {
        // 최대 체력 이상 검사
        if (health > _playerData.MaxHealth.Value)
        {
            _playerData.CurrentHealth.Value = _playerData.MaxHealth.Value;
        }
    }

    private void ClampExp(float currentExp)
    {
        if (_playerData.CurrentLevel.Value == _playerData.MAX_LEVEL)
        {
            _playerData.CurrentExp.Value = _playerData.MAX_EXP;
            
        }
    }

    private void LevelUp(float currentExp)
    {
        if (currentExp > _playerData.MAX_EXP && _playerData.CurrentLevel.Value <  _playerData.MAX_LEVEL)
        {
            _playerData.CurrentLevel.Value++;
            Debug.Log($"플레이어 레벨업해서 {_playerData.CurrentLevel.Value}");
            _playerData.CurrentExp.Value = currentExp - _playerData.MAX_EXP;
        }
    }
    
    private void ClampLevel(int level)
    {
        if (level > _playerData.MAX_LEVEL)
        {
            _playerData.CurrentLevel.Value = _playerData.MAX_LEVEL;
        }
    }

    public void TakeDamage(float damage)
    {
        if (_playerData.IsInvincible.Value)
        {
            Debug.Log($"{name} : 플레이어 무적");
        }
        else if (_playerData.IsDead.Value)
        {
            Debug.Log($"{name} : 플레이어 사망");
        }

            _playerData.CurrentHealth.Value -= (int)damage;

        if (_playerData.CurrentHealth.Value <= 0)
        {
            if (_playerData.ReviveCount.Value > 0)
            {
                _playerData.ReviveCount.Value--;
                _playerData.CurrentHealth.Value = (int)(_playerData.MaxHealth.Value * 0.5f);
                Debug.Log($"{name} : 플레이어 부활");
                return;
            }

            _playerData.CurrentHealth.Value = 0;
            _playerData.IsDead.Value = true;
            Debug.Log($"{name} : 플레이어 사망");
        }
    }

    public void SetUpdateEnhance(PlayerUpdateEnhance enhance)
    {
        if (!_coolDict.ContainsKey(enhance))
        {
            _coolDict[enhance] = Time.time;
        }
    }

    public void RemoveUpdateEnhance(PlayerUpdateEnhance enhance)
    {
        if (!_coolDict.ContainsKey(enhance)) return;

        _coolDict.Remove(enhance);
    }
}
