using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavMeshOff", story: "[NavMesh] Off", category: "Action", id: "feff0a8918e3838ca928d0b98b5aae10")]
public partial class NavMeshOffAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavMesh;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMesh.Value.enabled = false;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

