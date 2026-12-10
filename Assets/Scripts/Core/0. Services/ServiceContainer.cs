using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;
    private GameService _gameService;

    private void Awake()
    {
        Init();
        Register();
    }

    private void OnDestroy() => Unregister();

    private void Init()
    {
        _delayService = new(this);
        _gameService = new(false);
    }
    private void Register()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
        ServiceLocator.Register<IGameService>(_gameService);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<IDelayService>(_delayService);
        ServiceLocator.Unregister<IGameService>(_gameService);
    }
}
