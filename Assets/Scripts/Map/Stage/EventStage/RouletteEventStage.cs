using UnityEngine;

public class RouletteEventStage : EventStageBase
{
    [SerializeField] private Roulette _roulette;
    
    protected override void EventStageEnter()
    {
        ExitPortal.gameObject.SetActive(false); 
        _roulette.gameObject.SetActive(true);
        StageManager.Instance.OnRouletteExited += SpawnPortal;
    }

    protected override void EventStageExit()
    {
        StageManager.Instance.OnRouletteExited -= SpawnPortal;
    }

    protected override void SpawnPortal()
    {
        _roulette.gameObject.SetActive(false);
        ExitPortal.gameObject.SetActive(true);
    }
}
