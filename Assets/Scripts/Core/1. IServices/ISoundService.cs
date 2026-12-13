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
    
    public void ToggleBgmMuted(bool mute);
    public void ToggleSfxMuted(bool mute);

    public float BgmVolume { get; }
    public float SfxVolume { get; }
}
