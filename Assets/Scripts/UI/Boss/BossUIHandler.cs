using System;
using UnityEngine;

public class BossUIHandler : MonoBehaviour
{
    [SerializeField] private GameObject _bossHpCanvas;
    [SerializeField] private GameObject _playerExpBar;
    
    // ---------- Event Method ----------

    private void OnEnable() => BindBossStageEnterEvent();

    private void OnDisable() => UnbindBossStageEnterEvent();

    // ---------- Private Method ----------

    private void BindBossStageEnterEvent()
    {
        _bossHpCanvas.SetActive(false);
        StageManager.Instance.OnBossStageEntered += EnableBossHp;
    }
    
    private void UnbindBossStageEnterEvent()
    {
        StageManager.Instance.OnBossStageEntered -= EnableBossHp;
    }

    private void EnableBossHp()
    {
        _playerExpBar.SetActive(false);
        _bossHpCanvas.SetActive(true);
    }
}
