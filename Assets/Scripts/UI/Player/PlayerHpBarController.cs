using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHpBarController : MonoBehaviour
{
    [SerializeField] private Image _firstHpBar;
    [SerializeField] private Image _secondHpBar;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private float _lerpSpeed;

    private PlayerData _player;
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
        BindPlayerHpChangeEvents();
    }

    private void OnDisable() => UnBindPlayerHpChangeEvents();

    private void Update()
    {
        transform.forward = Vector3.forward;
        transform.eulerAngles = new Vector3(45f, transform.rotation.eulerAngles.y, 0f);
        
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
    
    private void RefreshCurrentHealth(int currentHealth)
    {
        _currentValue = _currentHealth;
        _currentHealth = currentHealth;
        _hpText.text = $"{_currentHealth}";
        ChangeFirstHpBar();
    }

    private void RefreshMaxHealth(int maxHealth)
    {
        _maxHealth = maxHealth;
        ChangeFirstHpBar();
    }
    
    private void CacheComponents()
    {
        _player = GetComponentInParent<PlayerData>();
    }

    private void BindPlayerHpChangeEvents()
    {
        _player.CurrentHealth.AddListener(RefreshCurrentHealth);
        _player.MaxHealth.AddListener(RefreshMaxHealth);
    }
    
    private void UnBindPlayerHpChangeEvents()
    {
        _player.CurrentHealth.RemoveListener(RefreshCurrentHealth);
        _player.MaxHealth.RemoveListener(RefreshMaxHealth);
    }

    private void Init()
    {
        _maxHealth = _player.MaxHealth.Value;
        _currentHealth = _player.CurrentHealth.Value;
        _hpText.text = $"{_currentHealth}";
    }
}
