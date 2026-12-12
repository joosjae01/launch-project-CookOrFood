using UnityEngine;

public interface IEffectService
{
    public void PlayInstantVFX(GameObject prefab, Vector3 position);
    public void PlayAura(GameObject prefab, Transform target);
    public void StopAura(GameObject prefab, Transform target);
    public void StopAura(Transform target);
}