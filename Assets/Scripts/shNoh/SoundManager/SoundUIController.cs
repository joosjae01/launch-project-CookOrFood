using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SoundUIController : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;

    private void OnEnable()
    {
        _bgmSlider.onValueChanged.AddListener(SetBgmVolme);
        _sfxSlider.onValueChanged.AddListener(SetSFXVolme);
    }

    private void OnDisable()
    {
        _bgmSlider.onValueChanged.RemoveListener(SetBgmVolme);
        _sfxSlider.onValueChanged.RemoveListener(SetSFXVolme);
    }

    public void SetBgmVolme(float volume)
    {
        // 로그 연산 값 전달
        _audioMixer.SetFloat("BGM", Mathf.Log10(volume) * 20);
    }
    
    public void SetSFXVolme(float volume)
    {
        // 로그 연산 값 전달
        _audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
    }
}
