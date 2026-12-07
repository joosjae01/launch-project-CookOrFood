using UnityEngine;

public class PlayerAnimHandler : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void ChangeClip(string clipName)
    {
        
    }
}
