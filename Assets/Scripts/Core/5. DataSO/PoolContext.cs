
using System;
using UnityEngine;

[Serializable]
public struct PoolContext
{
    [Header("원본 프리팹")]
    public GameObject Prefab;

    [Header("소환 수")]
    [Range(5, 100)]
    public int Count;
}
