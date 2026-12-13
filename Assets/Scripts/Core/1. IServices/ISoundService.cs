using UnityEngine;

public interface ISoundService
{
    public bool IsSfxMute { get; }
    public bool IsBgmMute { get; }

    public void PlayBgm(AudioClip clip);
    public void StopBgm();
    public void PlaySfx(AudioClip clip);

    public void SetBgmVolume(float volume);
    public void SetSfxVolume(float volume);
    
    public void MuteBgm(bool mute);
    public void MuteSfx(bool mute);
    public void UnMuteBgm(bool mute);
    public void UnMuteSfx(bool mute);
}
