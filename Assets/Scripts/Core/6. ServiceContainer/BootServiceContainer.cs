using UnityEngine;

public class BootServiceContainer : MonoBehaviour
{
    private static BootServiceContainer _instance;
    private GameService _gameService;

    private void Awake()
    {
        SetDontDestroy();
        CacheDependencies();
        Register();
    }

    private void OnDestroy()
    {
        RefreshInstance();
        Unregister();
    }

    private void SetDontDestroy()
    {
        if( _instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void RefreshInstance()
    {
        if (_instance != this) return;
        _instance = null;
    }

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
