using UnityEngine;

public class BootServiceContainer : MonoBehaviour
{
    private GameService _gameService;
    private EffectService _effectService;

    private void Awake()
    {
        CacheDependencies();
        Register();
    }

    private void OnDestroy() => Unregister();

    private void CacheDependencies()
    {
        _gameService = new GameService();
        _effectService = new EffectService();
    }

    private void Register()
    {
        ServiceLocator.Register<IGameService>(_gameService);
        ServiceLocator.Register<IEffectService>(_effectService);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<IGameService>();
        ServiceLocator.Unregister<IEffectService>();
    }
}
