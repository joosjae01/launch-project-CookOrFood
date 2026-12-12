using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class OnionRushAttack : AttackBase
{
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private LayerMask _wallLayer;
    [SerializeField] private float _lookPlayerTime;
    [SerializeField] private float _rushAttackTime;
    [SerializeField] private float _rushSpeed;

    
    private Vector3 _targetDir;
    private Vector3 _maxRushRange;
    private Vector3 _targetPosition;
    private bool _isCollided;
    private bool _isRushing;
    
    // ---------- Event Method ----------
    
    private void OnTriggerEnter(Collider collision)
    {
        if (!_isRushing) return;
        
        if (_playerLayer.Contains(collision.gameObject))
        {
            _isCollided = true;
            collision.gameObject.GetComponent<IDamageable>().TakeDamage(_monster.Data.Damage);   
            Debug.Log($"데미지 : {_monster.Data.Damage}");
        }
        else if (_wallLayer.Contains(collision.gameObject))
        {
            _isCollided = true;
        }
    }

    // ---------- Private Method ---------- 
    
    private IEnumerator RushRoutine()
    {
        _monster.NavMeshAgent.enabled = true;
        float elapsedTime = 0;

        while (elapsedTime < _lookPlayerTime)
        {
            if(_monster.Data.IsDead)
            {
                IsAttacking = false;
                yield break;
            }   
            
            LookAtPlayer();
            
            elapsedTime += Time.deltaTime;
            
            yield return null;
        }

        _targetDir = _targetPlayer.transform.position - transform.position;
        _targetDir.y = 0;
        _targetDir.Normalize();

        _targetPosition = _targetPlayer.transform.position;
        
        elapsedTime = 0;
        
        _monster.NavMeshAgent.enabled = false;
        
        _monster.Animator.SetTrigger("Attack");
        
        while (elapsedTime < _rushAttackTime)
        {
            if(_monster.Data.IsDead)
            {
                IsAttacking = false;
                yield break;
            }
            
            elapsedTime += Time.deltaTime;
            
            yield return null;
        }
        
        _isRushing = true;
        
        _maxRushRange = _targetPosition + (_targetDir * _monster.Data.AttackRange);
            
        while (!_isCollided && Vector3.Distance(_maxRushRange, transform.position) > 0.1f)
        {
            if(_monster.Data.IsDead)
            {
                IsAttacking = false;
                yield break;
            }
            
            transform.position = Vector3.MoveTowards(
                transform.position,
                _maxRushRange,
                Time.deltaTime * _rushSpeed
                );

            yield return null;
        }
        
        _isRushing = false;
        _maxRushRange = Vector3.zero;
    }

    private void LookAtPlayer()
    {
        Vector3 target = _targetPlayer.transform.position;
        target.y = transform.position.y;
        transform.LookAt(target);
    }
    
    // ---------- Public Method ----------
    
    public override void StartAttack()
    {
        IsAttacking = true;
        _isCollided = false;
        _isRushing = false;
        
        StartCoroutine(RushRoutine());
    }

    public void EndAttack()
    {
        IsAttacking = false;
    }
}
