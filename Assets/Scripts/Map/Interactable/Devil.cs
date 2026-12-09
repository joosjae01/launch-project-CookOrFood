using System;
using UnityEngine;

public class Devil : MonoBehaviour, IInteractable
{
    [SerializeField] private LayerMask _playerLayer; 
    
    public GameObject GameObject { get; }
    
    // ---------- Event Method ----------

    private void OnTriggerEnter(Collider other)
    {
        if (_playerLayer.Contains(other))
        {
            StageManager.Instance.OnDevilEntered?.Invoke();
        }
    }
}
