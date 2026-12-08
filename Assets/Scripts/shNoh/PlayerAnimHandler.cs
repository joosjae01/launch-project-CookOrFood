using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimHandler : MonoBehaviour
{
    [SerializeField] private List<PlayerAnimData> _animDatas;

    private Dictionary<PlayerState, string> _animDict = new();
    private Animator _animator;
    private PlayerData _playerData;
    private PlayerState _animState = PlayerState.Idle;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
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
        ChangeClip(_playerData.CurrentState);
    }

    private void ChangeClip(PlayerState state)
    {
        if (_playerData.CurrentState == _animState)
        {
            return;
        }

        _animState = state;
        _animator.Play(_animDict[state]);
        Debug.Log($"애니 핸들러 : {state} 애니메이션 시작");
    }
}
