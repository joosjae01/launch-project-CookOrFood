using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(fileName = "GradeTableSO", menuName = "Scriptable Objects/Enhance/GradeTableSO")]
public class GradeTableSO : ScriptableObject
{
    [SerializeField] private List<GradeWeight> _gradeWeights;
    [SerializeField] private float _luckBonus;

    public EnhanceGrade Roll(List<EnhanceBase> table, int luck)
    {
        float total = 0f;
        foreach (GradeWeight item in _gradeWeights)
        {
            if (HasGrade(table, item.Grade))
            {
                total += GetWeight(item, luck);
            }
        }

        float rand = Random.Range(0f, total);
        foreach (GradeWeight item in _gradeWeights)
        {
            if (!HasGrade(table, item.Grade)) continue;

            rand -= GetWeight(item, luck);
            if (rand <= 0f)
            {
                return item.Grade;
            }
        }

        return _gradeWeights[_gradeWeights.Count - 1].Grade;
    }

    private bool HasGrade(List<EnhanceBase> table, EnhanceGrade targetGrade)
    {
        foreach (EnhanceBase enhance in table)
        {
            if (enhance.Grade == targetGrade)
            {
                return true;
            }
        }
        return false;
    }

    private float GetWeight(GradeWeight item, int luck)
    {
        return item.Weight + ((int)item.Grade * luck * _luckBonus);
    }
}
