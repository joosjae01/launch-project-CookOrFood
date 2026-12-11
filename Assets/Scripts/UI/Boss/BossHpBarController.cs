using UnityEngine;
using UnityEngine.UI;

public class BossHpBarController : MonoBehaviour
{
    [SerializeField] private Image _firstHpBar;
    [SerializeField] private Image _secondHpBar;
    [SerializeField] private float _lerpSpeed;

    private MonsterController _boss;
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
        BindBossHpChangeEvents();
    }

    private void OnDisable() => UnBindBossHpChangeEvents();

    private void Update()
    {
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
        _boss = GetComponentInParent<MonsterController>();
    }

    private void BindBossHpChangeEvents()
    {
        _boss.Data.CurrentHealth.AddListener(RefreshCurrentHealth);
    }
    
    private void UnBindBossHpChangeEvents()
    {
        _boss.Data.CurrentHealth.RemoveListener(RefreshCurrentHealth);
    }

    private void Init()
    {
        _maxHealth = _boss.Data.MaxHealth;
        _currentHealth = _boss.Data.CurrentHealth.Value;
    }
}
