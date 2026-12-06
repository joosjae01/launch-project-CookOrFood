using System.Collections;
using UnityEngine;

public class BurgerAttack : AttackBase
{
    [SerializeField] private BurgerProjectile _projectilePrefab;

    private IPoolable _temp;
    private BossBurgerController _controller;
    private Vector3 _muzzlePoint;
    private float _duration;
    
    // ---------- Private Method ----------
    
    private IEnumerator BezierCurveJump()
    {
        Vector3 start = transform.position;
        Vector3 end = _targetPlayer.transform.position;
        Vector3 jumpPoint = new Vector3((end.x + start.x) / 2, 10f, (end.z + start.z) / 2);

        float t = 0;
        _duration = 1f;
        
        while (t < _duration)
        {
            Vector3 p4 = Vector3.Lerp(start, jumpPoint, t);
            Vector3 p5 = Vector3.Lerp(jumpPoint, end, t);
            
            transform.position = Vector3.Lerp(p4, p5, t);
            
            t += Time.deltaTime / _duration;
            yield return null;
        }
        
        _muzzlePoint = new Vector3(transform.position.x, transform.position.y + 0.8f, transform.position.z);

        for (int i = 0; i < 6; i++)
        {
            
        }
    }
    
    // ---------- Public Method ----------
    
    public override void StartAttack()
    {
        _controller = _monster.GameObject.GetComponent<BossBurgerController>();

        StartCoroutine(BezierCurveJump());
        
        
    }
}
