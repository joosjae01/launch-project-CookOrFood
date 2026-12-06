using UnityEngine;

public interface IVFXService
{
    public void PlayTemporaryVFX(GameObject prefab, Vector3 position);
    public void PlayContinuousVFX(GameObject prefab, Transform target);
    public void StopContinuousVFX(GameObject prefab, Transform target);
}
