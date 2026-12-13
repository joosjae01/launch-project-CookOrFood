using UnityEngine;

public class LobbySoundController : MonoBehaviour
{
    [SerializeField] private AudioClip _lobbyBgm;
    private ISoundService _soundService;

    private void Start()
    {
        GetServices();
        PlayBgm();
    }

    private void PlayBgm()
    {
        _soundService.PlayBgm(_lobbyBgm);
    }

    private void GetServices()
    {
        _soundService = ServiceLocator.Get<ISoundService>();
    }
}
