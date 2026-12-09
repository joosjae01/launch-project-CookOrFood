using UnityEngine;

public class BootServiceContainer : MonoBehaviour
{
    private GameService _gameService;

    private void Awake()
    {
        CacheDependencies();
        Register();
    }

    private void OnDestroy() => Unregister();

    private void CacheDependencies()
    {
        _gameService = new GameService(false);
    }

    private void Register()
    {
        ServiceLocator.Register<IGameService>(_gameService);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<IGameService>();
    }
}
