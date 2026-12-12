using System;
using UnityEngine;

public class BossUIBinder : MonoBehaviour
{
    [SerializeField] private GameObject _bossHpBar;
    [SerializeField] private GameObject _playerExpBar;
    
    // ---------- Event Method ----------

    private void OnEnable() => BindBossStageEnterEvent();

    private void OnDisable() => UnbindBossStageEnterEvent();

    // ---------- Private Method ----------

    private void BindBossStageEnterEvent()
    {
        _bossHpBar.SetActive(false);
        StageManager.Instance.OnBossStageEntered += EnableBossHp;
    }
    
    private void UnbindBossStageEnterEvent()
    {
        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnBossStageEntered -= EnableBossHp;
        }
    }

    private void EnableBossHp(MonsterController monster)
    {
        _playerExpBar.SetActive(false);
        _bossHpBar.SetActive(true);
    }
}
