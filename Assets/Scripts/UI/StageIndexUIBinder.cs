using TMPro;
using UnityEngine;

public class StageIndexUIBinder : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _stageIndexText;

    private int _chapterIndex;
    private int _stageIndex;
    
    // ---------- Event Method ----------

    private void OnEnable() => BindStageExitEvent();

    private void OnDisable() => UnbindStageExitEvent();

    private void Start() => ChangeStageIndex(); 
    
    // ---------- Private Method ----------

    private void ChangeStageIndex()
    {
        _chapterIndex = StageManager.Instance.CurrentChapterIndex;
        _stageIndex = StageManager.Instance.CurrentStageIndex;

        _stageIndexText.text = $"{_chapterIndex} - {_stageIndex}";
    }
    
    private void BindStageExitEvent()
    {
        StageManager.Instance.OnEntered += ChangeStageIndex;
        
        ChangeStageIndex();
    }

    private void UnbindStageExitEvent()
    {
        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnEntered -= ChangeStageIndex;
        }
    }
}
