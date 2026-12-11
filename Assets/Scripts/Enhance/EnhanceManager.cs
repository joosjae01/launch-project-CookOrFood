using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnhanceManager : SingletonBehaviour<EnhanceManager>
{
    [Header("적용된 강화")]
    [SerializeField] private List<EnhanceBase> _currentEnhace;

    [Header("기본 로직")]
    [SerializeField] private List<EnhanceBase> _basicLogic;

    [Header("강화 목록 SO")]
    [SerializeField] private EnhanceListSO _enhanceListSO;

    [Header("확률 SO")]
    [SerializeField] private GradeTableSO _gradeTable;

    [Header("행운 레벨")]
    [SerializeField] private int _luckLevel;

    private EnhanceController _enhanceController;

    private List<EnhanceBase> _totalEnhance = new();
    private List<EnhanceBase> _tempTable = new();
    private List<EnhanceBase> _candidates = new();

    private void Awake()
    {
        SetSingleton();
        CacheComponents();
    }
    private void Start() => Init();
    public void ApplyEnhance(EnhanceBase enhance)
    {
        if (enhance == null) return;
       
        if (!enhance.CanCoExist)
        {
            if (enhance is FireLogicEnhance) RemoveCoExist<FireLogicEnhance>(enhance);
            else if (enhance is MoveLogicEnhance) RemoveCoExist<MoveLogicEnhance>(enhance);
            else if (enhance is AttackLogicEnhance) RemoveCoExist<AttackLogicEnhance>(enhance);
            else if (enhance is BlockLogicEnhance) RemoveCoExist<BlockLogicEnhance>(enhance);
            else if (enhance is LateFireLogicEnhance) RemoveCoExist<LateFireLogicEnhance>(enhance);
        }

        if (!enhance.CanOverlap) _totalEnhance.Remove(enhance);

        _enhanceController.AddEnhance(enhance);
        _currentEnhace.Add(enhance);
    }

    public EnhanceBase GetRandom() => Pick(_totalEnhance);
    public List<EnhanceBase> GetRandom(int count)
    {
        List<EnhanceBase> result = new();

        _tempTable.Clear();
        _tempTable.AddRange(_totalEnhance);

        for(int i = 0; i < count; i++)
        {
            if (_tempTable.Count == 0) break;

            EnhanceBase item = Pick(_tempTable);
            result.Add(item);
            _tempTable.Remove(item);
        }

        Debug.Log("result:" + result.Count);
        return result;
    }

    public EnhanceBase GetRandom(HashSet<EnhanceGrade> gradeHash)
    {
        List<EnhanceBase> temp = new();
        foreach (EnhanceBase enhance in _totalEnhance)
        {
            if (gradeHash.Contains(enhance.Grade)) temp.Add(enhance);
        }

        return Pick(temp);
    }

    public List<EnhanceBase> GetRandom(HashSet<EnhanceGrade> gradeHash, int count)
    {
        List<EnhanceBase> temp = new();
        foreach (EnhanceBase enhance in _totalEnhance)
        {
            if (gradeHash.Contains(enhance.Grade)) temp.Add(enhance);
        }

        List<EnhanceBase> result = new();

        for (int i = 0; i < count; i++){
            EnhanceBase enhance = Pick(temp);
            result.Add(enhance);
            temp.Remove(enhance);
        }

        return result;
    }

    private EnhanceBase Pick(List<EnhanceBase> table)
    {
        EnhanceGrade grade = _gradeTable.Roll(table, _luckLevel);

        _candidates.Clear();
        foreach(EnhanceBase item in table)
        {
            if (item.Grade == grade) _candidates.Add(item);
        }

        return _candidates[Random.Range(0, _candidates.Count)];
    }

    private void RemoveCoExist<T>(EnhanceBase enhance) where T : EnhanceBase
    {
        T target = null;

        foreach (T logic in _currentEnhace.OfType<T>())
        {
            if (!logic.CanCoExist)
            {
                target = logic;
            }
        }

        if(target != null)
        {
            _enhanceController.RemoveEnhance(target);
            _currentEnhace.Remove(target);
        }
    }

    public void ResetEnhance() => _currentEnhace.Clear();

    private void CacheComponents()
    {
        _totalEnhance = _enhanceListSO.GetTotalEnhance();
    }

    private void Init()
    {
        PlayerController player = ServiceLocator.Get<PlayerController>();
        PlayerData playerData = ServiceLocator.Get<PlayerData>();
        WeaponController weapon = ServiceLocator.Get<WeaponController>();
        WeaponData weaponData = ServiceLocator.Get<WeaponData>();
        ProjectileData projectileData = ServiceLocator.Get<ProjectileData>();

        EnhanceContext context = new(player, playerData, weapon, weaponData, projectileData);
        _enhanceController = new(context);

        foreach(EnhanceBase logic in _basicLogic)
        {
            _enhanceController.AddEnhance(logic);
            _currentEnhace.Add(logic);
        }
    }
}