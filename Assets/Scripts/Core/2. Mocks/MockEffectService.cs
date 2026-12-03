using UnityEngine;

public class MockEffectService : MonoBehaviour, IEffectService
{
    private ParticleSystem _particle;
    private DelayService _delayService;

    private void Start()
    {
        _delayService = ServiceLocator.Get<DelayService>();
    }

    public void PlayVFX(GameObject vfx)
    {
        _particle = vfx.GetComponent<ParticleSystem>();
        _delayService.Run(_particle.main.duration, () =>
        {
            vfx.GetComponent<IPoolable>().ReturnToPool();
        });
    }
}
