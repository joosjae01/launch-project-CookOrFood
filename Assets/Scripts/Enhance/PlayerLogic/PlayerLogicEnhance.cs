
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerLogicEnhance", menuName = "Scriptable Objects/Enhance/Logic/Player")]
public abstract class PlayerUpdateEnhance : EnhanceBase
{
    [Header("실행 주기")]
    [field:SerializeField] public int Interval { get; private set; }
    public abstract void Perform(PlayerData data);
}
