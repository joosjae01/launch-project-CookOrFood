using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SoundUIController : MonoBehaviour
{
    
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _bgmMuteToggle;
    [SerializeField] private Toggle _sfxMuteToggle;
    [SerializeField] private Button _closeButton;
    
    private ISoundService _soundService;
    private ButtonSoundController _buttonSoundController;

    private void OnEnable()
    {
        BindEvents();
    }

    private void Start()
    {
        GetService();
        SetDefaultValue();
        ClosePanel();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }
    
    private void BindEvents()
    {
        _bgmSlider.onValueChanged.AddListener(SetBgmVolme);
        _sfxSlider.onValueChanged.AddListener(SetSFXVolme);
        _bgmMuteToggle.onValueChanged.AddListener(ToggleBgmMuted);
        _sfxMuteToggle.onValueChanged.AddListener(ToggleSfxMuted);
        _closeButton.onClick.AddListener(ClosePanel);
        if (_buttonSoundController != null)
        _closeButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
    }

    private void SetDefaultValue()
    {
        _bgmSlider.value = _soundService.BgmVolume;
        _sfxSlider.value = _soundService.SfxVolume;
        _bgmMuteToggle.isOn = _soundService.IsBgmMute;
        _sfxMuteToggle.isOn = _soundService.IsSfxMute;
    }

    private void UnbindEvents()
    {
        _bgmSlider.onValueChanged.RemoveListener(SetBgmVolme);
        _sfxSlider.onValueChanged.RemoveListener(SetSFXVolme);
        _bgmMuteToggle.onValueChanged.RemoveListener(ToggleBgmMuted);
        _sfxMuteToggle.onValueChanged.RemoveListener(ToggleSfxMuted);
        // _closeButton.onClick.RemoveAllListeners();
        _closeButton.onClick.RemoveListener(ClosePanel);
        if (_buttonSoundController != null)
        _closeButton.onClick.RemoveListener(_buttonSoundController.PlayButtonSound);
    }
    
    private void GetService()
    {
        if (_buttonSoundController == null)
        {
            _buttonSoundController = ServiceLocator.Get<ButtonSoundController>();
        }
        _soundService = ServiceLocator.Get<ISoundService>();
    }

    public void SetBgmVolme(float volume)
    {
        _soundService.SetBgmVolume(volume);
    }
    
    public void SetSFXVolme(float volume)
    {
        _soundService.SetSfxVolume(volume);
    }

    public void ToggleBgmMuted(bool state)
    {
        _soundService.ToggleBgmMuted(state);
    }

    public void ToggleSfxMuted(bool state)
    {
        _soundService.ToggleSfxMuted(state);
    }

    public void OpenPanel()
    {
        transform.gameObject.SetActive(true);
    }

    private void ClosePanel()
    {
        transform.gameObject.SetActive(false);
    }
}
