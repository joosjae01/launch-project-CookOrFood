using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimHandler : MonoBehaviour
{
    [SerializeField] private List<PlayerAnimData> _animDatas;

    private Dictionary<PlayerState, string> _animDict = new();
    private Animator _animator;
    private PlayerData _playerData;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        foreach (PlayerAnimData data in _animDatas)
        {
            _animDict.Add(data.Type, data.Clip.name);
        }
    }

    private void Start()
    {
        _playerData = ServiceLocator.Get<PlayerData>();
    }

    private void LateUpdate()
    {
        if (_playerData.IsDead.Value)
        {
            ChangeClip(PlayerState.Die);
        }
        else if (_playerData.IsAttacking.Value)
        {
            ChangeClip(PlayerState.Attack);
        }
        else if (_playerData.IsMoving.Value)
        {
            ChangeClip(PlayerState.Move);
        }
        else
        {
            ChangeClip(PlayerState.Idle);
        }
    }

    private void ChangeClip(PlayerState state)
    {
        _animator.Play(_animDict[state]);
    }
}
