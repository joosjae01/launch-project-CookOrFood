using UnityEditor;
using UnityEngine;
public struct AuraVFXData
{
    public GameObject Prefab;
    public Transform Target;

    public AuraVFXData(GameObject prefab, Transform target)
    {
        Prefab = prefab;
        Target = target;
    }
}
