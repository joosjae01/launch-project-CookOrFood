using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // 삭제

public class SoundManager : SingletonBehaviour<SoundManager>
{
    [SerializeField] private AudioSource _sfxPlayer;
    [SerializeField] private AudioSource _bgmPlayer;
    [SerializeField] private List<BGMData> _bgmList;
    [SerializeField] private List<UISFXData> _UISFXList;
    [SerializeField] private List<InterfaceSFXData> _interfaceSFXList;
    [SerializeField] private List<PlayerSFXData> _playerSFXList;
    [SerializeField] private List<MonsterSFXData> _monsterSFXList;
    
    private Dictionary<UISFXType, AudioClip> _UISFXDict;
    private Dictionary<InterfaceSFXType, AudioClip> _interfaceSFXDict;
    private Dictionary<PlayerSFXType, AudioClip> _playerSFXDict;
    private Dictionary<MonsterSFXType, AudioClip> _monsterSFXDict;
    private Dictionary<BGMType, AudioClip> _bgmDict;

    private void Awake()
    {
        InitArray();
        CacheComponents();
        SetAudioDict();
        SetSingleton();
    }

    private void CacheComponents()
    {
        _bgmPlayer = GetComponent<AudioSource>();
        _sfxPlayer = GetComponent<AudioSource>();
    }

    private void InitArray() // List와 Dict 초기화
    {
        _UISFXDict = new ();
        _interfaceSFXDict = new ();
        _playerSFXDict = new ();
        _monsterSFXDict = new ();
        _bgmDict = new ();
    }

    private void SetAudioDict() // List를 순회하며 Dict를 채움
    {
        foreach (UISFXData sfx in _UISFXList)
        {
            _UISFXDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (InterfaceSFXData sfx in _interfaceSFXList)
        {
            _interfaceSFXDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (PlayerSFXData sfx in _playerSFXList)
        {
            _playerSFXDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (MonsterSFXData sfx in _monsterSFXList)
        {
            _monsterSFXDict.Add(sfx.Type, sfx.Clip);
        }
        
        foreach (BGMData bgm in _bgmList)
        {
            _bgmDict.Add(bgm.Type, bgm.Clip);
        }
    }

    // 효과음 요청 메서드 --------------------------------------------------
    public void RequestUISFX(UISFXType sfxType) // UI
    {
        _sfxPlayer.PlayOneShot(_UISFXDict[sfxType]);
    }

    public void RequestInterfaceSFX(InterfaceSFXType sfxType) // 인터페이스
    {
        _sfxPlayer.PlayOneShot(_interfaceSFXDict[sfxType]);
    }

    public void RequestPlayerSFX(PlayerSFXType sfxType) // 플레이어
    {
        _sfxPlayer.PlayOneShot(_playerSFXDict[sfxType]);
    }

    public void RequestMonsterSFX(MonsterSFXType sfxType) // 몬스터
    {
        _sfxPlayer.PlayOneShot(_monsterSFXDict[sfxType]);
    }

    // 배경음 요청 메서드 -----------------------------------------------------
    public void RequestBGM(BGMType bgmType)
    {
        _bgmPlayer.clip = _bgmDict[bgmType];
        _bgmPlayer.Play();
    }
}
