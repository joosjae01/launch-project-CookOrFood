using UnityEngine;
using UnityEngine.UI;

public class TitleUIController : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _creditButton;
    [SerializeField] private GameObject _credit;
    [SerializeField] private SceneTypeSO _sceneTypeSO;
    [SerializeField] private AudioClip _titleBgm;

    private IGameService _gameService;
    private IFadeService _fadeService;
    private ISoundService _soundService;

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
    }

    private void BindEvents()
    {
        _startButton.onClick.AddListener(GoToLobby);
        _creditButton.onClick.AddListener(ActiveCredit);
    }

    private void UnbindEvents()
    {
        _startButton.onClick.RemoveListener(GoToLobby);
        _creditButton.onClick.RemoveListener(ActiveCredit);
    }

    private void FadeInOut() => _fadeService.FadeOut(1.5f);
    private void PlayBgm() => _soundService.PlayBgm(_titleBgm);
}
