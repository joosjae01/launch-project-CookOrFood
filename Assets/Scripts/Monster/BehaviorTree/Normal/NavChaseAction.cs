using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavChase", story: "[Monser] Chase [Player] with [Nav]", category: "Action", id: "6528991fabf2c95fdc870cefebd54ae2")]
public partial class NavChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Monser;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Nav;

    protected override Status OnStart()
    {
        Nav.Value.enabled = true;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!Nav.Value.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(Monser.Value.transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                Nav.Value.Warp(hit.position);
            }
        }
        
        if(!Nav.Value.isActiveAndEnabled || !Nav.Value.isOnNavMesh)
        {
            return Status.Running;
        }

        Nav.Value.SetDestination(Player.Value.transform.position);
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

