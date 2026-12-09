using System.Collections.Generic;
using UnityEngine;

public abstract class StageBase : MonoBehaviour
{
    public abstract StageType StageType { get;}
    public Transform PlayerSpawnPoint;
    public ExitPortal ExitPortal;
    
    public List<MonsterController> RemainMonsterList = new();
    
    public void ResetStage()
    {
        ExitPortal.gameObject.SetActive(false);
    }

    public void ClearStage()
    {
        ExitPortal.gameObject.SetActive(true);
    }

    public abstract void Enter();

    public abstract void Exit();
}
