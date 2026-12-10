using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_x_ChapterData", menuName = "Scriptable Objects/Stage/ChapterData", order = int.MaxValue)]
public class SO_ChapterData : ScriptableObject
{
    [Header("해당 챕터 스테이지 리스트 ")]
    public List<SO_StageData> StageList;
}
