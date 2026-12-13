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
    
    private ButtonSoundController _buttonSoundController;
    private IGameService  _gameService;

    private void OnEnable()
    {
        BindEvents();
    }

    private void Start()
    {
        GetServices();
        ClosePanel();
    }
    
    private void OnDisable()
    {
        UnbindEvents();
    }
    
    private void BindEvents()
    {
        _soundButton.onClick.AddListener(_soundUIController.OpenPanel);
        _pauseButton.onClick.AddListener(OpenPanel);
        _pauseButton.onClick.AddListener(_gameService.Pause);
        _resumeButton.onClick.AddListener(_gameService.Resume);
        _resumeButton.onClick.AddListener(ClosePanel);
        if (_buttonSoundController != null)
        {
            _pauseButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
            _soundButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
            _resumeButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
        }
    }

    private void UnbindEvents()
    {
        _soundButton.onClick.RemoveListener(_soundUIController.OpenPanel);
        _pauseButton.onClick.RemoveListener(_gameService.Pause);
        _pauseButton.onClick.RemoveListener(OpenPanel);
        _resumeButton.onClick.RemoveListener(_gameService.Resume);
        _resumeButton.onClick.RemoveListener(ClosePanel);
        if (_buttonSoundController != null)
        {
            _pauseButton.onClick.RemoveListener(_buttonSoundController.PlayButtonSound);
            _soundButton.onClick.RemoveListener(_buttonSoundController.PlayButtonSound);
            _resumeButton.onClick.RemoveListener(_buttonSoundController.PlayButtonSound);
        }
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
