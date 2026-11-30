using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;
    private MonsterService _monsterService;

    private void Awake()
    {
        Init();
        Inject();
    }

    private void Init()
    {
        _delayService = new(this);
        _monsterService = new();
    }
    private void Inject()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
        ServiceLocator.Register<IMonsterService>(_monsterService);
    }
}
