using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnhanceListSO", menuName = "Scriptable Objects/Core/EnhanceListSO")]
public class EnhanceListSO : ScriptableObject
{
    [Header("플레이어 / 무기 강화")]
    [Header("플레이어 스테이터스")][SerializeField] private List<PlayerStatEnhance> _playerStatusEnhance;
    [Header("무기 스테이터스")][SerializeField] private List<WeaponStatEnhance> _weaponStatusEnhance;
    [Header("플레이어 지속 효과")][SerializeField] private List<PlayerUpdateEnhance> _playerUpdateEnhances;

    [Header("투사체 강화")]
    [Header("기본 발사 강화")][SerializeField] private List<FireLogicEnhance> _fireLogicEnhance;
    [Header("추가 발사 강화")][SerializeField] private List<LateFireLogicEnhance> _latefireLogicEnhance;
    [Header("이동 강화")][SerializeField] private List<MoveLogicEnhance> _moveLogicEnhance;
    [Header("공격 강화")][SerializeField] private List<AttackLogicEnhance> _attackLogicEnhance;
    [Header("충돌 강화")][SerializeField] private List<BlockLogicEnhance> _blockLogicEnhance;

    public List<EnhanceBase> GetTotalEnhance()
    {
        List<EnhanceBase> enhanceList = new();

        foreach(EnhanceBase playerStat in _playerStatusEnhance) enhanceList.Add(playerStat);
        foreach (EnhanceBase weaponStat in _weaponStatusEnhance) enhanceList.Add(weaponStat);
        foreach(EnhanceBase playerUpdate in _playerUpdateEnhances) enhanceList.Add(playerUpdate);
        foreach(EnhanceBase fire in _fireLogicEnhance) enhanceList.Add(fire);
        foreach (EnhanceBase lateFire in _latefireLogicEnhance) enhanceList.Add(lateFire);
        foreach(EnhanceBase move in _moveLogicEnhance) enhanceList.Add(move);
        foreach(EnhanceBase attack in _attackLogicEnhance) enhanceList.Add(attack);
        foreach(EnhanceBase block in _blockLogicEnhance) enhanceList.Add(block);

        return enhanceList;
    }
}
