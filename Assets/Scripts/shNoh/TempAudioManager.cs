using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // 삭제

public class TempAudioManager : SingletonBehaviour<TempAudioManager>
{
    [SerializeField] private AudioSource _sfxPrefab; // 효과음 재생 프리팹
    [SerializeField] private AudioSource _bgmPrefab; // 배경음 재생 프리팹
    [SerializeField] private List<BGMData> _bgmList;
    [SerializeField] private List<SFXData> _sfxList;
    
    private Dictionary<SFXType, AudioClip> _sfxDict;
    private Dictionary<BGMType, AudioClip> _bgmDict;
    private AudioSource _sfxPlayer;
    private AudioSource _bgmPlayer;

    private void Awake()
    {
        InitFields();
        SetAudioDict();
        SetSingleton();
    }

    private void OnEnable()
    {
        InitPlayerInstance();
    }

    private void Start()
    {
        
    }

    private void LateUpdate()
    {
        // TODO : 실행이 확인되고 난 후 재생되어야 하는 것들은 여기에 담으면 좋을 거 같음
    }

    private void InitPlayerInstance() // 각 오디오 재생자 생성
    {
        _sfxPlayer = Instantiate(_sfxPrefab, transform);
        _bgmPlayer = Instantiate(_bgmPrefab, transform);
    }

    private void InitFields() // List와 Dict 초기화
    {
        _bgmList = new();
        _sfxList = new();
        _sfxDict = new ();
        _bgmDict = new ();
    }

    private void SetAudioDict() // List를 순회하며 Dict를 채움
    {
        foreach (var sfx in _sfxList)
        {
            _sfxDict.Add(sfx.Type, sfx.Clip);
        }
        foreach (var bgm in _bgmList)
        {
            _bgmDict.Add(bgm.Type, bgm.Clip);
        }
    }

    public void RequestSFX(SFXType sfxType) // 효과음 재생자에 효과음 요청
    {
        _sfxPlayer.clip = _sfxDict[sfxType];
    }

    public void RequestBGM(BGMType bgmType) // 배경음 재생자에 배경음을 요청
    {
        _bgmPlayer.clip = _bgmDict[bgmType];
        _bgmPlayer.Play();
    }
}
