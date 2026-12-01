using UnityEngine;
using UnityEngine.InputSystem;

public class NohTestA : MonoBehaviour
{
    [SerializeField] private InputActionReference _testQ;
    [SerializeField] private InputActionReference _testW;
    [SerializeField] private InputActionReference _testE;
    [SerializeField] private InputActionReference _testR;
    [SerializeField] private InputActionReference _testA;
    [SerializeField] private InputActionReference _testS;
    [SerializeField] private InputActionReference _testD;
    [SerializeField] private InputActionReference _testF;

    private void OnEnable()
    {
        BindActionEnable();
        BindActionPerformed();
        SoundManager.Instance.RequestBGM(BGMType.Title);
    }

    private void OnDisable()
    {
        UnbindActionPerformed();
        UnbindActionEnable();
    }

    private void BindActionEnable()
    {
        _testQ.action.Enable();
        _testW.action.Enable();
        _testE.action.Enable();
        _testR.action.Enable();
        _testA.action.Enable();
        _testS.action.Enable();
        _testD.action.Enable();
        _testF.action.Enable();
    }

    private void BindActionPerformed()
    {
        _testQ.action.performed += TestQ;
        _testW.action.performed += TestW;
        _testE.action.performed += TestE;
        _testR.action.performed += TestR;
        _testA.action.performed += TestA;
        _testS.action.performed += TestS;
        _testD.action.performed += TestD;
        _testF.action.performed += TestF;
    }

    private void UnbindActionPerformed()
    {
        _testQ.action.performed -= TestQ;
        _testW.action.performed -= TestW;
        _testE.action.performed -= TestE;
        _testR.action.performed -= TestR;
        _testA.action.performed -= TestA;
        _testS.action.performed -= TestS;
        _testD.action.performed -= TestD;
        _testF.action.performed -= TestF;
    }

    private void UnbindActionEnable()
    {
        _testQ.action.Disable();
        _testW.action.Disable();
        _testE.action.Disable();
        _testR.action.Disable();
        _testA.action.Disable();
        _testS.action.Disable();
        _testD.action.Disable();
        _testF.action.Disable();
    }

    private void TestQ(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestBGM(BGMType.Title);
        Debug.Log("타이틀 BGM으로 전환");
    }

    private void TestW(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestBGM(BGMType.Lobby);
        Debug.Log("로비 BGM으로 전환");
    }

    private void TestE(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestBGM(BGMType.Battle);
        Debug.Log("전투 BGM으로 전환");
    }

    private void TestR(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestAttackSFX(AttackSFXType.ChainAttack);
        Debug.Log($"체인 공격 SFX 재생");
    }

    private void TestA(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestUISFX(UISFXType.TouchButton);
        Debug.Log("버튼 터치 SFX 재생");
    }

    private void TestS(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestPlayerSFX(PlayerSFXType.Hit);
        Debug.Log("플레이어 피격 SFX 재생");
    }

    private void TestD(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestMonsterSFX(MonsterSFXType.Hit);
        Debug.Log("몬스터 피격 SFX 재생");
    }

    private void TestF(InputAction.CallbackContext ctx)
    {
        SoundManager.Instance.RequestInterfaceSFX(InterfaceSFXType.Roulette_Rotate);
        Debug.Log($"룰렛 회전 소리 재생");
    }
}
