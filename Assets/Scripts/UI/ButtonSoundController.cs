using UnityEngine;

public class ButtonSoundController : MonoBehaviour
{
    [SerializeField] private AudioClip _buttonSfx;

    private ISoundService _soundService;

    private void Awake() => Register();
    private void Start() => GetServices();
    private void OnDestroy() => Unregister();

    public void PlayButtonSound() => _soundService.PlaySfx(_buttonSfx);

    private void GetServices()
    {
        _soundService = ServiceLocator.Get<ISoundService>();
    }

    private void Register()
    {
        ServiceLocator.Register<ButtonSoundController>(this);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<ButtonSoundController>(this);
    }
}
