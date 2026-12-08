using UnityEngine;

public class OnionEventSender : MonoBehaviour
{
    private OnionRushAttack _attack;

    // ---------- Event Method ----------
    
    private void Awake() => CacheComponents();

    // ---------- Private Method ----------
    
    private void CacheComponents()
    {
        _attack = GetComponentInParent<OnionRushAttack>();
    }
    
    // ---------- Public Method ----------
    
    public void OnEndAnim()
    {
        _attack.EndAttack();
    }
}
