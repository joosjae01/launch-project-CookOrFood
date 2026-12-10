using System.Collections.Generic;
using UnityEngine;

public class MonsterScanner : MonoBehaviour
{

    [Header("타겟 마커")][SerializeField] private GameObject _vfx;
    private MonsterController _target;
    
    private List<MonsterController> _currentMonster = new();
    private float _minDist;
    private IEffectService _effectService;

    private void OnEnable() => BindEnterAction();
    private void Start() => Init();
    private void Update() => SetTarget();

    private void BindEnterAction() => StageManager.Instance.OnEntered += GetCurrentMonster;

    private void GetCurrentMonster()
    {
        _currentMonster = StageManager.Instance.CurrentStage.RemainMonsterList;
    }

    private void SetTarget()
    {
        if (!_currentMonster.Contains(_target))
        {
            if(_target != null) _effectService.StopAura(_vfx, _target.transform);
            _target = null;
        }

        if (_target == null) _minDist = int.MaxValue;
        else _minDist = Vector3.Distance(transform.position, _target.transform.position);

        foreach (MonsterController monster in _currentMonster)
        {
            float tempDist = Vector3.Distance(transform.position, monster.transform.position);
            if (_minDist > tempDist)
            {
                _minDist = tempDist;

                if (_target != monster && _target != null) _effectService.StopAura(_vfx, _target.transform);
                _target = monster;
                _effectService.PlayAura(_vfx, _target.transform);
            }
        }
    }

    public MonsterController GetTarget() => _target;
    private void Init() => _effectService = ServiceLocator.Get<IEffectService>();
}
