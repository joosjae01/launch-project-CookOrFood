using System;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHpBarController : MonoBehaviour
{
    [SerializeField] private Image _firstHpBar;
    [SerializeField] private Image _secondHpBar;
    [SerializeField] private float _lerpSpeed;

    private MonsterController _monster;
    private float _maxHealth;
    private float _currentHealth;
    private float _previousValue;
    private float _currentValue;
    private bool _isSecondBarChanging;

    // ---------- Event Method ----------

    private void Awake() => CacheComponents();

    private void OnEnable()
    {
        Init();
        BindMonsterHpChangeEvents();
    }

    private void OnDisable() => UnBindMonsterHpChangeEvents();

    private void Update()
    {
        transform.forward = Vector3.back;
        transform.eulerAngles = new Vector3(-45f, transform.rotation.eulerAngles.y, 0f);
        
        if (!_isSecondBarChanging) return;
        
        ChangeSecondHpBar();
    }

    // ---------- Private Method ----------

    private void ChangeFirstHpBar()
    {
        _firstHpBar.fillAmount = _currentHealth / _maxHealth;
        _isSecondBarChanging = true;
    }

    private void ChangeSecondHpBar()
    {
        float t = _lerpSpeed * Time.deltaTime;
        
        _currentValue = Mathf.Lerp(_currentValue, _currentHealth, t);

        _secondHpBar.fillAmount = _currentValue / _maxHealth;

        if ((_currentValue - _currentHealth) < 1.5f)
        {
            _currentValue = _currentHealth;
            _secondHpBar.fillAmount = _currentValue / _maxHealth;
            
            _isSecondBarChanging = false;
        }
    }
    
    private void RefreshCurrentHealth(float currentHealth)
    {
        _currentValue = _currentHealth;
        _currentHealth = currentHealth;
        ChangeFirstHpBar();
    }
    
    private void CacheComponents()
    {
        _monster = GetComponentInParent<MonsterController>();
    }

    private void BindMonsterHpChangeEvents()
    {
        _monster.Data.CurrentHealth.AddListener(RefreshCurrentHealth);
    }
    
    private void UnBindMonsterHpChangeEvents()
    {
        _monster.Data.CurrentHealth.RemoveListener(RefreshCurrentHealth);
    }

    private void Init()
    {
        _maxHealth = _monster.Data.MaxHealth;
        _currentHealth = _monster.Data.CurrentHealth.Value;
    }
}
