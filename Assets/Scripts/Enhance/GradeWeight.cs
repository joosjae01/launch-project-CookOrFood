using System;
using UnityEngine;

[Serializable]
public struct GradeWeight
{
    public EnhanceGrade Grade;
    public float Weight;

    public GradeWeight(EnhanceGrade grade, float weight)
    {
        Grade = grade;
        Weight = weight;
    }
}
