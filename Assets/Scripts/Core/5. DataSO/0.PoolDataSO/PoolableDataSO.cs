using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolableDataSO", menuName = "Scriptable Objects/Core/PoolableDataSO")]
public class PoolableDataSO : ScriptableObject
{
    private List<PoolContext> _poolContexts = new();
    [Header("투사체")][SerializeField] private List<PoolContext> _projectileContexts;
    [Header("몬스터")][SerializeField] private List<PoolContext> _monsterContexts;
    [Header("이펙트")][SerializeField] private List<PoolContext> _effectContexts;
    [Header("전리품")][SerializeField] private List<PoolContext> _trophyContexts;

    public List<PoolContext> GetContexts()
    {
        _poolContexts.Clear();

        _poolContexts.AddRange(_projectileContexts);
        _poolContexts.AddRange(_monsterContexts);
        _poolContexts.AddRange(_effectContexts);
        _poolContexts.AddRange(_trophyContexts);

        return _poolContexts;
    }
}
