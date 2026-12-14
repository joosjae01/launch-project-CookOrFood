using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class StageManager : SingletonBehaviour<StageManager>
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private List<StageBase> _stages;
    [SerializeField] private List<SO_ChapterData> _chapterDatas;
    [SerializeField] private AudioClip _mainBgm;
    
    private StageBase _tutorialStage;
    private StageBase _bossStage;
    private StageBase _currentStage;
    private List<MonsterController> _currentMonsters = new();
    private List<StageBase> _combatStageList = new();
    private List<StageBase> _eventStageList = new();
    private GameObject _stagePrefab;
    private Vector3 _mapPosition;
    private int _stageIndex;
    private int _shuffleIndex;
    private IFadeService _fadeService;
    private IDelayService _delayService;
    private ISoundService _soundService;
    
    public StageBase CurrentStage { get => _currentStage; }
    public event Action OnEntered;
    public event Action OnExited;
    public Action OnAngelEntered;
    public Action OnDevilEntered;
    public Action OnRouletteEntered;
    public Action OnAngelExited;
    public Action OnDevilExited;
    public Action OnRouletteExited;
    public Action OnAllMonsterDead;
    public Action<MonsterController> OnBossStageEntered;
    public Action OnBossDead;
    
    // TODO 추후 챕터 추가 시에 현재 ChapterIndex 받아올 변수
    [HideInInspector] public int CurrentChapterIndex;
    [HideInInspector] public int CombatStageIndex; // StageSO 분류용
    public int CurrentStageIndex => _stageIndex; 

    // ---------- Event Method ----------
    
    private void Awake()
    { 
        SetSingleton();
        
        InitStages();
        _stageIndex = 0;
        CombatStageIndex = 0;
        
        // TODO 추후 로비씬에서 ChapterIndex 받게되면 제거필요
        CurrentChapterIndex = 1;
    }

    private void Start()
    {
        _player = ServiceLocator.Get<PlayerController>();
        _fadeService = ServiceLocator.Get<IFadeService>();
        _delayService = ServiceLocator.Get<IDelayService>();
        _soundService = ServiceLocator.Get<ISoundService>();

        _soundService.PlayBgm(_mainBgm);
        StartStage();
    }
    
    // ---------- Private Method ----------
    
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
        _fadeService.FadeOut();
        _currentStage = SetStage();
        _currentStage.gameObject.SetActive(true);
        _currentStage.ResetStage();
        
        _currentStage.transform.position = Vector3.zero;
        _currentStage.Enter();

        _currentMonsters.Clear();
        _currentMonsters.AddRange(_currentStage.RemainMonsterList);

        OnEntered?.Invoke();
        
        _player.transform.position = _currentStage.PlayerSpawnPoint.position;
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
    
    // TODO 추후 챕터 추가시
    // 챕터별 ChapterSO 반환해주는 함수
    private SO_ChapterData GetChapterMonsterList()
    {
        return _chapterDatas[CurrentChapterIndex - 1]; // Chapter시작이 0이 아닌 1부터 시작
    }
    
    // ---------- Public Method ----------

    public void ExitStage()
    {
        _fadeService.FadeIn();
        foreach(MonsterController monster in _currentMonsters)
        {
            if (monster.gameObject.activeSelf) monster.ReturnToPool();
            IEffectService effectService = ServiceLocator.Get<IEffectService>();
            effectService.StopAura(monster.transform);
        }

        // TODO 페이드아웃
        
        _currentStage.Exit();
        _stageIndex++;
        OnExited?.Invoke();

        // TODO 페이드인
        _delayService.RunRealTime(1.5f, () =>
        {
            _currentStage.gameObject.SetActive(false);
            StartStage();
        });
    }

    public SO_StageData GetCurrentStageMonsterSO()
    {
        return _chapterDatas[0].StageList[CombatStageIndex];
    }
}
