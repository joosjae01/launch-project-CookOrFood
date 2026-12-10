using UnityEngine;

public class SoundService : MonoBehaviour, ISoundService
{
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    private void Awake() => Register();
    private void OnDestroy() => Unregister();

    public void PlayBgm(AudioClip clip)
    {
        _bgmSource.clip = clip;
        _bgmSource.Play();
    }

    public void PlaySfx(AudioClip clip) => _sfxSource.PlayOneShot(clip);

    public void SetBgmVolume(float volume) => _bgmSource.volume = volume;
    public void SetSfxVolume(float volume) => _sfxSource.volume = volume;

    public void StopBgm() => _bgmSource.Stop();

    private void Register() => ServiceLocator.Register<ISoundService>(this);
    private void Unregister() => ServiceLocator.Unregister<ISoundService>(this);
}
