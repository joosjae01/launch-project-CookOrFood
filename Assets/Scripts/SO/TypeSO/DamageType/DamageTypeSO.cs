using UnityEngine;

[CreateAssetMenu(fileName = "DamageTypeSO", menuName = "Scriptable Objects/Enhance/DamageTypeSO")]
public class DamageTypeSO : ScriptableObject
{
    [SerializeField] private string _desc;

    public void Info()
    {
        Debug.Log(_desc);
    }
}
