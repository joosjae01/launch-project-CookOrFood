using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;

    private void Awake()
    {
        Init();
        Inject();
    }

    private void Init()
    {
        _delayService = new(this);
    }
    private void Inject()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
    }
}
