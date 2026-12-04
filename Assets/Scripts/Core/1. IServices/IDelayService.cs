using System;
using UnityEngine;

public interface IDelayService
{
    public Coroutine Run(float sec, Action action);
    public void Stop(Coroutine routine);
}
