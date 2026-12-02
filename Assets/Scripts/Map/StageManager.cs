using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class StageManager : SingletonBehaviour<StageManager>
{
    [SerializeField] private InputActionReference _changeStageAction;
    [SerializeField] private GameObject _player;
    [SerializeField] private List<StageBase> _stages;
    [SerializeField] private List<SO_ChapterMonster> _chapterMonsters;
    
    private Dictionary<int, SO_ChapterMonster> _chapterMonsterDic = new();
    private StageBase _tutorialStage;
    private StageBase _bossStage;
    private List<StageBase> _combatStageList = new();
    private List<StageBase> _eventStageList = new();
    private int _stageIndex;
    private int _shuffleIndex;
    private int _currentChapterIndex;
    private StageBase _currentStage;
    private GameObject _stagePrefab;
    private Vector3 _mapPosition;

    public StageBase CurrentStage { get => _currentStage; }
    public event Action OnEntered;
    public event Action OnExited;

    // ---------- Event Method ----------
    
    private void Awake()
    { 
        SetSingleton();
        
        InitStages();
        _stageIndex = 0;
    }

    private void OnEnable()
    {
        // 맵 변경 테스트용 InputSystem
        //_changeStageAction.action.Enable();
        //_changeStageAction.action.performed += ActionExit;
    }

    private void Start()
    {
        StartStage();
        SetMonsterList();
    }
    
    // ----------------------------------

    private void InitStages()
    { 
        for (int i = 0; i < _stages.Count; i++)
        {
            _stagePrefab = Instantiate(_stages[i].gameObject, null);
            
            switch (_stages[i].StageType)
            {
                case StageType.Tutorial:
                    _stagePrefab.SetActive(false);
                    _tutorialStage = _stagePrefab.GetComponent<StageBase>();
                    break;
                case StageType.Combat:
                    _stagePrefab.SetActive(false);
                    _combatStageList.Add(_stagePrefab.GetComponent<StageBase>());
                    break;
                case StageType.Event:
                    _eventStageList.Add(_stagePrefab.GetComponent<StageBase>());
                    _stagePrefab.SetActive(false);
                    break;
                case StageType.Boss:
                    _stagePrefab.SetActive(false);
                    _bossStage = _stagePrefab.GetComponent<StageBase>();
                    break;
            }
        }
    }
    
    private void StartStage()
    {
        _currentStage = SetStage();
        _currentStage.gameObject.SetActive(true);
        _currentStage.ResetStage();
        
        _currentStage.transform.position = Vector3.zero;
        
        _currentStage.Enter();
        OnEntered?.Invoke();
        
        _player.transform.position = _currentStage.PlayerSpawnPoint.position;
        
        _stageIndex++;
    }

    private StageBase SetStage()
    {
        if (_stageIndex == 0)
        {
            return _tutorialStage;
        }

        if (_stageIndex == 18)
        {
            return _bossStage;
        }
        
        if (_stageIndex % 3 != 0)
        {
            if (_shuffleIndex == 4)
            {
                ShuffleStage();
                _shuffleIndex = 0;
            }
            return _combatStageList[_shuffleIndex++];
        }
        
        if (_stageIndex % 3 == 0)
        {
            int index = Random.Range(0, _eventStageList.Count);
            
            return _eventStageList[index];
        }

        return null;
    }

    private void ShuffleStage()
    {
        for (int i = _combatStageList.Count; i > 0; i--)
        {
            int index = Random.Range(0, i);
            
            (_combatStageList[i - 1], _combatStageList[index]) =
                (_combatStageList[index], _combatStageList[i - 1]);
        }
    }
    
    // 몬스터 킬 테스트용 InputSystem 
    private void ActionExit(InputAction.CallbackContext context)
    {
        if (_currentStage is TutorialStage || _currentStage is CombatStage)
        {
            if (_currentStage.RemainMonsterList.Count == 0) return;
            _currentStage.RemainMonsterList[0].Dead();
            return;
        }

        _currentStage.ClearStage();
    }

    public void ExitStage()
    {
        // TODO 페이드아웃
        
        _currentStage.Exit();
        OnExited?.Invoke();
        
        _currentStage.gameObject.SetActive(false);
        
        // TODO 페이드인
        
        StartStage();
    }

    private void SetMonsterList()
    {
        for (int i = 0; i < _chapterMonsters.Count; i++)
        {
            _chapterMonsterDic[i] = _chapterMonsters[i];
        }
    }

    // 챕터별 MonsterList 반환해주는 함수
    public SO_ChapterMonster GetMonsterList()
    {
        return _chapterMonsters[0];
    }
}
