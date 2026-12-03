using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolableDataSO", menuName = "Scriptable Objects/Core/PoolableDataSO")]
public class PoolableDataSO : ScriptableObject
{
    [SerializeField] private List<PoolContext> _poolContexts;
    public List<PoolContext> PoolContexts => _poolContexts;
}
