using UnityEngine;

public class SoundService : MonoBehaviour, ISoundService
{
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    private void Awake() => Register();
    private void OnDestroy() => Unregister();
    
    public float BgmVolume {get => _bgmSource.volume;}
    public float SfxVolume {get => _sfxSource.volume;}

    public bool IsSfxMute
    {
        get => _sfxSource.mute;
    }
    public bool IsBgmMute
    {
        get => _bgmSource.mute;
    }

    public void PlayBgm(AudioClip clip)
    {
        _bgmSource.clip = clip;
        _bgmSource.Play();
    }

    public void PlaySfx(AudioClip clip) => _sfxSource.PlayOneShot(clip);

    public void SetBgmVolume(float volume) => _bgmSource.volume = volume;
    public void SetSfxVolume(float volume) => _sfxSource.volume = volume;

    public void StopBgm() => _bgmSource.Stop();

    public void ToggleBgmMuted(bool state)
    {
        _bgmSource.mute = state;
    }

    public void ToggleSfxMuted(bool state)
    {
        _sfxSource.mute = state;
    }
    
    private void Register() => ServiceLocator.Register<ISoundService>(this);
    private void Unregister() => ServiceLocator.Unregister<ISoundService>(this);
}
