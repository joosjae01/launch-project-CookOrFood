using System;
using UnityEngine;

public interface IDelayService
{
    public Coroutine Run(float sec, Action action);
    public Coroutine RunRealTime(float sec, Action action);
    public void Stop(Coroutine routine);
}
