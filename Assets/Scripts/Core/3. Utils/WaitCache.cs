using System.Collections.Generic;
using UnityEngine;

public static class WaitCache
{
    private static Dictionary<float, WaitForSeconds> _waitDictionary = new();
    private static Dictionary<float, WaitForSecondsRealtime> _waitRealTimeDictionary = new();

    public static WaitForSeconds GetWait(float time)
    {
        if (_waitDictionary.TryGetValue(time, out WaitForSeconds wait)) return wait;
        _waitDictionary[time] = new WaitForSeconds(time);
        return _waitDictionary[time];
    }

    public static WaitForSecondsRealtime GetWaitRealTime(float time)
    {
        if (_waitRealTimeDictionary.TryGetValue(time, out WaitForSecondsRealtime wait)) return wait;
        _waitRealTimeDictionary[time] = new WaitForSecondsRealtime(time);
        return _waitRealTimeDictionary[time];
    }
}
