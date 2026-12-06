using System;
using System.Collections.Generic;
using UnityEngine;

public class BossBurgerEventSender : MonoBehaviour
{
    [SerializeField] private LayerMask _playerLayerMask;
    private BurgerAttack _attack;
    private BoxCollider _collider;

    private HashSet<GameObject> _player = new(); 

    // ---------- Event Method ----------
    
    private void Awake() => CacheComponents();

    private void OnTriggerEnter(Collider other)
    {
        if (_playerLayerMask.Contains(other))
        {
            if(!_player.Contains(other.gameObject))
            {
                _player.Add(other.gameObject);
            }
            
            other.gameObject.GetComponent<IDamageable>().TakeDamage(_attack.JumpDamage);
        }
    }
    
    // ---------- Private Method ----------

    private void CacheComponents()
    {
        _attack = GetComponentInParent<BurgerAttack>();
        _collider = GetComponent<BoxCollider>();
    }
    
    // ---------- Public Method ----------

    public void OnJumpStart()
    {
        _attack.OnJumpStart();
    }

    public void OnColliderEnable()
    {
        _collider.enabled = true;
    }

    public void OnColliderDisable()
    {
        _collider.enabled = false;
        _player.Clear();
    }
}
