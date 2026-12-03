using System;
using System.Collections;
using UnityEngine;

public class DelayService : IDelayService
{
    private MonoBehaviour _runner;

    public DelayService(MonoBehaviour runner)
    {
        _runner = runner;
    }

    public Coroutine Run(float sec, Action action)
    {
        return _runner.StartCoroutine(DelayRoutine(sec, action));
    }

    public void Stop(Coroutine routine)
    {
        if(routine != null && _runner != null)
        {
            _runner.StopCoroutine(routine);
        }
    }

    private IEnumerator DelayRoutine(float sec, Action action)
    {
        yield return WaitCache.GetWait(sec);
        action?.Invoke();
    }
}
