using System;
using UnityEngine;

public class Angel : MonoBehaviour, IInteractable
{
    [SerializeField] private LayerMask _playerLayer; 
    
    public GameObject GameObject { get; }
    
    // ---------- Event Method ----------
    
    private void OnTriggerEnter(Collider other)
    {
        if (_playerLayer.Contains(other))
        {
            StageManager.Instance.OnAngelEntered?.Invoke();
        }
    }
}
