using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SoundUIController : MonoBehaviour
{
    
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _bgmMuteToggle;
    [SerializeField] private Toggle _sfxMuteToggle;
    [SerializeField] private Button _closeButton;
    
    private SoundService _soundService;

    private void OnEnable()
    {
        _bgmSlider.onValueChanged.AddListener(SetBgmVolme);
        _sfxSlider.onValueChanged.AddListener(SetSFXVolme);
        _bgmMuteToggle.onValueChanged.AddListener(ToggleBgmMuted);
        _sfxMuteToggle.onValueChanged.AddListener(ToggleSfxMuted);
        _closeButton.onClick.AddListener(ClosePanel);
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
        _closeButton.onClick.RemoveListener(ClosePanel);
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
