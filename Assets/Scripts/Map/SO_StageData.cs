using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_x_StageData", menuName = "Scriptable Objects/Stage/StageData", order = int.MaxValue)]
public class SO_StageData : ScriptableObject
{
    [Header("소환되는 몬스터 리스트")]
    public List<GameObject> MonsterList;

    [Header("소환되는 몬스터 수")] 
    public int MonsterCount;
}
