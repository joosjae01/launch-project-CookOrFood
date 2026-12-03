using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "[Monster] Chase [Player] with [NavMesh]", category: "Action", id: "6a6392042a3d8fa6e1f5681928f0c8d5")]
public partial class ChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Monster;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavMesh;
    protected override Status OnStart()
    {
        NavMesh.Value.enabled = true;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMesh.Value.SetDestination(Player.Value.transform.position);
        
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

