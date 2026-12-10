using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private Button _toLobbyButton;
    [SerializeField] private SceneTypeSO _sceneTypeSO;
    

    private IGameService _gameService;

    private void Awake() => gameObject.SetActive(false);

    private void OnEnable()
    {
        if(_gameService == null) _gameService = ServiceLocator.Get<IGameService>();
        _gameService.Pause();
        
        BindEvents();
    }

    private void OnDisable() => UnbindEvents();

    public void SetLoseText(bool isDead)
    {
        if (isDead)
        {
            _resultText.text = "패배";
            gameObject.SetActive(true);
        }
    }

    public void SetWinText()
    {
        _resultText.text = "승리!";
        gameObject.SetActive(true);
    }

    private void GoToLobby()
    {
        _gameService.Resume();
        _gameService.ChangeScene(_sceneTypeSO);
    }

    private void BindEvents() => _toLobbyButton.onClick.AddListener(GoToLobby);
    private void UnbindEvents() => _toLobbyButton.onClick.RemoveListener(GoToLobby);
}
