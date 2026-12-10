using UnityEngine;

public interface ISoundService
{
    public void PlayBgm(AudioClip clip);
    public void StopBgm();
    public void PlaySfx(AudioClip clip);

    public void SetBgmVolume(float volume);
    public void SetSfxVolume(float volume);
}
