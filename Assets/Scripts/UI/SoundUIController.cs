using UnityEngine;
using UnityEngine.UI;

public class SoundUIController : MonoBehaviour
{
    
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _muteToggle;
    
    private SoundService _soundService;

    private void OnEnable()
    {
        _bgmSlider.onValueChanged.AddListener(SetBgmVolme);
        _sfxSlider.onValueChanged.AddListener(SetSFXVolme);
        _muteToggle.onValueChanged.AddListener(SetMute);
    }
    
    private void Start()
    {
        _soundService = ServiceLocator.Get<SoundService>();
    }

    private void OnDisable()
    {
        _bgmSlider.onValueChanged.RemoveListener(SetBgmVolme);
        _sfxSlider.onValueChanged.RemoveListener(SetSFXVolme);
        _muteToggle.onValueChanged.RemoveListener(SetMute);
    }

    public void SetBgmVolme(float volume)
    {
        _soundService.SetBgmVolume(volume);
    }
    
    public void SetSFXVolme(float volume)
    {
        _soundService.SetSfxVolume(volume);
    }

    public void SetMute(bool state)
    {
        SoundManager.Instance.SetMute(state);
    }
}
