using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SoundUIController : MonoBehaviour
{
    
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _bgmMuteToggle;
    [SerializeField] private Toggle _sfxMuteToggle;
    
    private SoundService _soundService;

    private void OnEnable()
    {
        _bgmSlider.onValueChanged.AddListener(SetBgmVolme);
        _sfxSlider.onValueChanged.AddListener(SetSFXVolme);
        _bgmMuteToggle.onValueChanged.AddListener(ToggleBgmMuted);
        _sfxMuteToggle.onValueChanged.AddListener(ToggleSfxMuted);
    }
    
    private void Start()
    {
        _soundService = ServiceLocator.Get<SoundService>();
    }

    private void OnDisable()
    {
        _bgmSlider.onValueChanged.RemoveListener(SetBgmVolme);
        _sfxSlider.onValueChanged.RemoveListener(SetSFXVolme);
        _bgmMuteToggle.onValueChanged.RemoveListener(ToggleBgmMuted);
        _sfxMuteToggle.onValueChanged.RemoveListener(ToggleSfxMuted);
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
}
