using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
        BindEvents();
    }

    private void OnDestroy() => UnbindEvents();

    private void BindEvents()
    {
        _playerData.CurrentState.AddListener(ChangeClip);
    }

    private void UnbindEvents()
    {
        _playerData.CurrentState.RemoveListener(ChangeClip);
    }

    private void ChangeClip(PlayerState state)
    {
        if (_playerData.CurrentState.Value == _animState && _playerData.CurrentState.Value != PlayerState.Attack) return;

        _animState = state;

        if (!_playerData.CanAnimate) _animState = PlayerState.Idle;

        _animator.Play(_animDict[_animState], -1, 0f);
    }
}
