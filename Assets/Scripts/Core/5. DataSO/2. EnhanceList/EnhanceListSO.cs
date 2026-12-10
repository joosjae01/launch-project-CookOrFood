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
    [Header("대미지 계산 강화")][SerializeField] private List<CalculateLogicEnhance> _calcLogicEnhance;

    public List<EnhanceBase> GetTotalEnhance()
    {
        List<EnhanceBase> enhanceList = new();

        enhanceList.AddRange(_playerStatusEnhance);
        enhanceList.AddRange(_weaponStatusEnhance);
        enhanceList.AddRange(_playerUpdateEnhances);
        enhanceList.AddRange(_fireLogicEnhance);
        enhanceList.AddRange(_latefireLogicEnhance);
        enhanceList.AddRange(_moveLogicEnhance);
        enhanceList.AddRange(_attackLogicEnhance);
        enhanceList.AddRange(_blockLogicEnhance);
        enhanceList.AddRange(_calcLogicEnhance);

        return enhanceList;
    }
}
