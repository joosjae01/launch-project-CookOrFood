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

    private Vector3 _targetPosition;
    private float _prevSpeed;
    private bool _isCollided;
    
    // ---------- Event Method ----------

    private void OnCollisionEnter(Collision collision)
    {
        _isCollided = true;
        
        if (_playerLayer.Contains(collision.gameObject))
        {
            _isCollided = true;
            collision.gameObject.GetComponent<IDamageable>().TakeDamage(_monster.Data.Damage);   
            Debug.Log($"데미지 : {_monster.Data.Damage}");
        }
        else if (_wallLayer.Contains(collision.collider.gameObject))
        {
            _isCollided = true;
        }
    }

    // ---------- Private Method ---------- 
    
    private IEnumerator RushRoutine()
    {
        float elapsedTime = 0;

        while (elapsedTime < _lookPlayerTime)
        {
            transform.LookAt(_targetPlayer.transform);
            
            elapsedTime += Time.deltaTime;
            
            yield return null;
        }
        
        IDelayService delayService = ServiceLocator.Get<IDelayService>();
        
        _targetPosition = _targetPlayer.transform.position;
        
        _monster.Animator.SetTrigger("Attack");
        
        delayService.Run(_rushAttackTime, () =>
        {
            
            //TODO 수정필요
            //transform.Translate((_targetPosition - transform.position), Space.World);
        });

        float distance = Vector3.Distance(transform.position, _targetPosition);
        
        while (distance > 0.1f && !_isCollided)
        {
            distance = Vector3.Distance(transform.position, _targetPosition);
            
            yield return null;
        }
        
        IsAttacking = false;
    }
    
    // ---------- Public Method ----------
    
    public override void StartAttack()
    {
        IsAttacking = true;

        StartCoroutine(RushRoutine());
    }
}
