using UnityEngine;

[CreateAssetMenu(fileName = "MonsterSO", menuName = "Scriptable Objects/MonsterSO")]
public class MonsterSO : ScriptableObject
{
    public string name;
    public float damage;
    public float speed;
    public float attackRange;
    public float attackCoolTime;
    public float maxHealth;
}
