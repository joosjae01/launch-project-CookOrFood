using System;
using UnityEngine;

public class Roulette : MonoBehaviour,IInteractable
{
    [SerializeField] private LayerMask _playerLayer; 
    
    public GameObject GameObject { get; }
    
    // ---------- Event Method ----------
    
    private void OnTriggerEnter(Collider other)
    {
        if (_playerLayer.Contains(other))
        {
            StageManager.Instance.OnRouletteEntered?.Invoke();
        }
    }
}
