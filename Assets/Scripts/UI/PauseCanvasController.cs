using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseCanvasController : MonoBehaviour
{
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _soundButton;
    [SerializeField] private Button _lobbyButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private SoundUIController _soundUIController;
    [SerializeField] private SceneTypeSO _sceneTypeSO;
    
    private ButtonSoundController _buttonSoundController;
    private IGameService  _gameService;

    private void Start()
    {
        GetServices();
        ClosePanel();
        BindEvents();
    }
    
    private void OnDestroy() => UnbindEvents();
    
    private void BindEvents()
    {
        _soundButton.onClick.AddListener(_soundUIController.OpenPanel);
        _pauseButton.onClick.AddListener(OpenPanel);
        _resumeButton.onClick.AddListener(ClosePanel);
        
        _pauseButton.onClick.AddListener(_gameService.Pause);
        _resumeButton.onClick.AddListener(_gameService.Resume);
        
        _lobbyButton.onClick.AddListener(() => _gameService.ChangeScene(_sceneTypeSO));
        _lobbyButton.onClick.AddListener(() => _gameService.Resume());
        
        if (_buttonSoundController == null)
        {
            _buttonSoundController = ServiceLocator.Get<ButtonSoundController>();
        }
        _pauseButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
        _soundButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
        _resumeButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
        _lobbyButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
    }

    private void UnbindEvents()
    {
        _soundButton.onClick.RemoveAllListeners();
        _pauseButton.onClick.RemoveAllListeners();
        _resumeButton.onClick.RemoveAllListeners();
        _lobbyButton.onClick.RemoveAllListeners();
    }

    private void GetServices()
    {
        if (_soundUIController == null)
        _buttonSoundController = ServiceLocator.Get<ButtonSoundController>();
        if (_gameService == null)
            _gameService = ServiceLocator.Get<IGameService>();
    }

    private void OpenPanel()
    {
        _pausePanel.SetActive(true);
    }

    private void ClosePanel()
    {
        _pausePanel.SetActive(false);
    }
}
