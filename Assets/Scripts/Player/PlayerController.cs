using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private GameObject _reviveVfx;
    private Dictionary<PlayerUpdateEnhance, float> _coolDict = new();
    private List<PlayerUpdateEnhance> _coolCache = new();
    private IEffectService _effectService;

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

    private void Start()
    {
        _effectService = ServiceLocator.Get<IEffectService>();
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<PlayerController>(this);
        ServiceLocator.Unregister<PlayerData>(_playerData);
    }

    private void Update()
    {
        foreach (KeyValuePair<PlayerUpdateEnhance, float> pair in _coolDict)
        {
            if (Time.time >= pair.Value)
            {
                pair.Key.Perform(_playerData);
                _coolCache.Add(pair.Key);
            }
        }

        foreach (PlayerUpdateEnhance enhance in _coolCache)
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
        if (health > _playerData.MaxHealth.Value)
        {
            _playerData.CurrentHealth.Value = _playerData.MaxHealth.Value;
        }
    }

    private void LevelUp(float currentExp)
    {
        if (_playerData.CurrentLevel.Value != _playerData.MAX_LEVEL)
        {
            if (_playerData.CurrentExp.Value >= _playerData.MAX_EXP)
            {
                _playerData.CurrentLevel.Value++;
                _playerData.CurrentExp.Value %= _playerData.MAX_EXP;
            }
        }
        else if (_playerData.CurrentLevel.Value == _playerData.MAX_LEVEL)
        {
            if (_playerData.CurrentExp.Value == _playerData.MAX_EXP) return;
            _playerData.CurrentExp.Value = _playerData.MAX_EXP;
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
        if (_playerData.IsInvincible.Value) return;
        else if (_playerData.IsDead.Value) return;

        _playerData.CurrentHealth.Value -= (int)damage;

        if (_playerData.CurrentHealth.Value <= 0)
        {
            if (_playerData.ReviveCount.Value > 0)
            {
                _playerData.ReviveCount.Value--;
                _playerData.CurrentHealth.Value = (int)(_playerData.MaxHealth.Value * 0.5f);
                _effectService.PlayInstantVFX(_reviveVfx, transform.position);
                return;
            }

            _playerData.CurrentHealth.Value = 0;
            _playerData.IsDead.Value = true;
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