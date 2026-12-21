using UnityEngine;

public class BootServiceContainer : MonoBehaviour
{
    private static BootServiceContainer _instance;
    private GameService _gameService;

    private void Awake()
    {
        if (!SetDontDestroy()) return;
        Application.targetFrameRate = 60;
        CacheDependencies();
        Register();
    }

    private void OnDestroy()
    {
        if (_instance != this) return;
        RefreshInstance();
        Unregister();
    }

    private bool SetDontDestroy()
    {
        if( _instance != null)
        {
            Destroy(gameObject);
            return false;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        return true;
    }

    private void RefreshInstance()
    {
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
        ServiceLocator.Unregister<IGameService>(_gameService);
    }
}
