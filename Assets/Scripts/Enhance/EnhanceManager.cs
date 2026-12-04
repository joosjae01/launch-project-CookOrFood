using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnhanceManager : SingletonBehaviour<EnhanceManager>
{
    [SerializeField] private List<EnhanceBase> _currentEnhace;
    [SerializeField] private List<EnhanceBase> _totalEnhance;
    [SerializeField] private List<EnhanceBase> _basicLogic;

    private EnhanceController _enhanceController;

    private void Awake() => SetSingleton();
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

    public EnhanceBase GetRandom()
    {
        if (_totalEnhance.Count == 0) return null;
        int select = Random.Range(0, _totalEnhance.Count);
        Debug.Log(_totalEnhance[select]);
        return _totalEnhance[select];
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