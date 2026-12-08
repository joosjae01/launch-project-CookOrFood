using UnityEngine;
using UnityEngine.UI;

public class TitleUIController : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private SceneTypeSO _sceneTypeSO;

    private IGameService _gameService;

    private void OnEnable() => BindEvents();
    private void Start() => GetServices();
    private void OnDisable() => UnbindEvents();

    private void GoToLobby()
    {
        _gameService.ChangeScene(_sceneTypeSO);
    }

    private void GetServices()
    {
        _gameService = ServiceLocator.Get<IGameService>();
    }

    private void BindEvents()
    {
        _startButton.onClick.AddListener(GoToLobby);
    }

    private void UnbindEvents()
    {
        _startButton.onClick.RemoveListener(GoToLobby);
    }
}
