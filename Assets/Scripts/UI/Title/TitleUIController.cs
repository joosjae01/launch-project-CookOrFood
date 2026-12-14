using UnityEngine;
using UnityEngine.UI;

public class TitleUIController : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _creditButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private GameObject _credit;
    [SerializeField] private SoundUIController _soundOption;
    [SerializeField] private SceneTypeSO _sceneTypeSO;
    [SerializeField] private AudioClip _titleBgm;

    private IGameService _gameService;
    private IFadeService _fadeService;
    private ISoundService _soundService;
    private ButtonSoundController _buttonSound;

    private void OnEnable() => BindEvents();
    private void Start()
    {
        GetServices();
        FadeInOut();
        PlayBgm();
    }
    private void OnDisable() => UnbindEvents();

    private void GoToLobby() => _gameService.ChangeScene(_sceneTypeSO);
    private void ActiveCredit() => _credit.SetActive(true);

    private void GetServices()
    {
        _gameService = ServiceLocator.Get<IGameService>();
        _fadeService = ServiceLocator.Get<IFadeService>();
        _soundService = ServiceLocator.Get<ISoundService>();
        _buttonSound = ServiceLocator.Get<ButtonSoundController>();
    }

    private void BindEvents()
    {
        _startButton.onClick.AddListener(GoToLobby);
        _startButton.onClick.AddListener(() => _buttonSound.PlayButtonSound());
        _creditButton.onClick.AddListener(ActiveCredit);
        _creditButton.onClick.AddListener(() => _buttonSound.PlayButtonSound());
        _settingsButton.onClick.AddListener(_soundOption.OpenPanel);
        _settingsButton.onClick.AddListener(() => _buttonSound.PlayButtonSound());
    }

    private void UnbindEvents()
    {
        _startButton.onClick.RemoveListener(GoToLobby);
        _startButton.onClick.RemoveListener(() => _buttonSound.PlayButtonSound());
        _creditButton.onClick.RemoveListener(ActiveCredit);
        _creditButton.onClick.RemoveListener(() => _buttonSound.PlayButtonSound());
        _settingsButton.onClick.RemoveListener(_soundOption.OpenPanel);
        _settingsButton.onClick.RemoveListener(() => _buttonSound.PlayButtonSound());
    }

    private void FadeInOut() => _fadeService.FadeOut(1.5f);
    private void PlayBgm() => _soundService.PlayBgm(_titleBgm);
}
