using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestKeyBinder : SingletonBehaviour<TestKeyBinder>
{
    [SerializeField] private InputActionReference _testAction;

    public InputAction TestKeyInput  => _testAction.action;

    // ---------- Event Method ----------
    
    private void OnEnable()
    {
        _testAction.action.Enable();
    }
}
