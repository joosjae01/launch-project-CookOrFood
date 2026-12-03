using UnityEngine;

public class MockEffectService : IEffectService
{
    public void PlayVFX(GameObject vfx)
    {
        Debug.Log($"MockEffectService : {vfx.name}");
    }
}
