using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // 삭제

public class TempAudioManager : SingletonBehaviour<TempAudioManager>
{
    [SerializeField] private AudioSource _sfxPlayer;
    [SerializeField] private AudioSource _bgmPlayer;
    [SerializeField] private List<BGMData> _bgmList;
    [SerializeField] private List<SFXData> _UISFXList;
    [SerializeField] private List<SFXData> _interfaceSFXList;
    [SerializeField] private List<SFXData> _playerSFXList;
    [SerializeField] private List<SFXData> _monsterSFXList;
    
    private Dictionary<SFXType, AudioClip> _sfxDict;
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
        _sfxDict = new ();
        _bgmDict = new ();
    }

    private void SetAudioDict() // List를 순회하며 Dict를 채움
    {
        foreach (SFXData sfx in _UISFXList)
        {
            _sfxDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (SFXData sfx in _interfaceSFXList)
        {
            _sfxDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (SFXData sfx in _playerSFXList)
        {
            _sfxDict.Add(sfx.Type, sfx.Clip);
        }

        foreach (SFXData sfx in _monsterSFXList)
        {
            _sfxDict.Add(sfx.Type, sfx.Clip);
        }
        
        foreach (BGMData bgm in _bgmList)
        {
            _bgmDict.Add(bgm.Type, bgm.Clip);
        }
    }

    public void RequestSFX(SFXType sfxType) // 효과음 재생자에 효과음 요청
    {
        _sfxPlayer.PlayOneShot(_sfxDict[sfxType]);
    }

    public void RequestBGM(BGMType bgmType) // 배경음 재생자에 배경음을 요청
    {
        _bgmPlayer.clip = _bgmDict[bgmType];
        _bgmPlayer.Play();
    }
}
