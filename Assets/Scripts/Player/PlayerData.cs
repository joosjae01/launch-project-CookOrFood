using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public readonly float MAX_EXP = 100f; // 레벨 업 하기 위한 최대 경험치
    public readonly int MAX_LEVEL = 20; // 최대 레벨

    [Header("초기 최대 체력 설정 값")]
    [SerializeField] private int _maxHealth;
    [field : SerializeField] public float Speed  { get; set; } // 이동 속도
    [field : SerializeField] public string Name { get; set; } // 캐릭터 이름

    public ObservableProperty<int> MaxHealth = new(0); // 최대 체력
    public ObservableProperty<int> CurrentHealth = new(0); // 현재 체력
    public ObservableProperty<float> CurrentExp = new(0); // 현재 경험치
    public ObservableProperty<int> CurrentLevel = new(1); // 현재 레벨
    public ObservableProperty<bool> IsDead = new(false); // 사망 여부
    public ObservableProperty<int> ReviveCount = new(0); // 부활 가능 횟수
    public ObservableProperty<bool> IsInvincible = new(false); // 무적 여부
    public ObservableProperty<bool> IsAttacking = new(false); // 공격 여부
    public ObservableProperty<bool> IsMoving = new(false);

    private void Awake() => InitData();
    
    private void InitData()
    { 
        MaxHealth.Value = _maxHealth;
        CurrentHealth.Value = _maxHealth;
    }

    private void Start()
    {
        //GameManager.Instance.CurrentPlayerData = this;
    }
}
