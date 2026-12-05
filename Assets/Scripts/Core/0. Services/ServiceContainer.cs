using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;
    private MonsterService _monsterService;
    private MockEffectService _effectService;
    private GameService _gameService;

    private void Awake()
    {
        Init();
        Register();
    }

    private void Init()
    {
        _delayService = new(this);
        _monsterService = new();
        _effectService = new();
        _gameService = new();
    }
    private void Register()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
        ServiceLocator.Register<IMonsterService>(_monsterService);
        ServiceLocator.Register<IEffectService>(_effectService);
        ServiceLocator.Register<IGameService>(_gameService);
    }
}
