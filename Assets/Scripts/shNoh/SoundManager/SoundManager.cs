using System.Collections.Generic;
using UnityEngine;

public class SoundManager : SingletonBehaviour<SoundManager>
{
    [SerializeField] private AudioSource _bgmPlayer;
    [SerializeField] private List<BGMData> _bgmList;
    [SerializeField] private AudioSource _sfxPlayer;
    [SerializeField] private List<UISFXData> _uiSFXList;
    [SerializeField] private List<InterfaceSFXData> _interfaceSFXList;
    [SerializeField] private List<PlayerSFXData> _playerSFXList;
    [SerializeField] private List<AttackSFXData> _attackSFXList;
    [SerializeField] private List<MonsterSFXData> _monsterSFXList;
    
    private Dictionary<BGMType, AudioClip> _bgmDict;
    private Dictionary<UISFXType, AudioClip> _uiSFXDict;
    private Dictionary<InterfaceSFXType, AudioClip> _interfaceSFXDict;
    private Dictionary<PlayerSFXType, AudioClip> _playerSFXDict;
    private Dictionary<AttackSFXType, AudioClip> _attackSFXDict;
    private Dictionary<MonsterSFXType, AudioClip> _monsterSFXDict;

    private void Awake()
    {
        InitArray();
        SetAudioDict();
        SetSingleton();
    }

    private void InitArray() // List와 Dict 초기화
    {
        _bgmDict = new ();
        _uiSFXDict = new ();
        _interfaceSFXDict = new ();
        _playerSFXDict = new ();
        _attackSFXDict = new();
        _monsterSFXDict = new ();
    }

    private void SetAudioDict() // List를 순회하며 Dict를 채움
    {
        foreach (BGMData bgm in _bgmList)
        {
            _bgmDict.Add(bgm.Type, bgm.Clip);
        }
        
        foreach (UISFXData sfx in _uiSFXList)
        {
            _uiSFXDict.Add(sfx.Type, sfx.Clip);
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

        foreach (AttackSFXData sfx in _attackSFXList)
        {
            _attackSFXDict.Add(sfx.Type, sfx.Clip);
        }
    }
    // 배경음 요청 메서드 -----------------------------------------------------
    public void RequestBGM(BGMType bgmType)
    {
        _bgmPlayer.clip = _bgmDict[bgmType];
        _bgmPlayer.Play();
    }

    public void SetBgmVolume(float volume)
    {
        _bgmPlayer.volume = volume;
    }

    // 효과음 요청 메서드 --------------------------------------------------
    public void RequestUISFX(UISFXType sfxType) // UI
    {
        _sfxPlayer.PlayOneShot(_uiSFXDict[sfxType]);
    }

    public void RequestInterfaceSFX(InterfaceSFXType sfxType) // 인터페이스
    {
        _sfxPlayer.PlayOneShot(_interfaceSFXDict[sfxType]);
    }

    public void RequestPlayerSFX(PlayerSFXType sfxType) // 플레이어
    {
        _sfxPlayer.PlayOneShot(_playerSFXDict[sfxType]);
    }

    public void RequestAttackSFX(AttackSFXType sfxType)
    {
        _sfxPlayer.PlayOneShot(_attackSFXDict[sfxType]);
    }

    public void RequestMonsterSFX(MonsterSFXType sfxType) // 몬스터
    {
        _sfxPlayer.PlayOneShot(_monsterSFXDict[sfxType]);
    }

    public void SetBGMVolume(float volume)
    {
        _bgmPlayer.volume = volume;
    }
    
    public void SetSFXVolume(float volume)
    {
        _sfxPlayer.volume = volume;
    }

    public void SetBGMMute(bool state)
    {
        _bgmPlayer.mute = state;
    }

    public void SetSFXMute(bool state)
    {
        _sfxPlayer.mute = state;
    }
    
}
