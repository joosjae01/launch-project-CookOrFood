using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseCanvasController : MonoBehaviour
{
    [SerializeField] private Button _pauseButton;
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
    }
    
    private void OnDisable()
    {
        UnbindEvents();
    }
    
    private void BindEvents()
    {
        _pauseButton.onClick.AddListener(_soundUIController.OpenPanel);
        if (_soundUIController != null)
        _pauseButton.onClick.AddListener(_buttonSoundController.PlayButtonSound);
        _pauseButton.onClick.AddListener(_gameService.Pause);
    }

    private void UnbindEvents()
    {
        _pauseButton.onClick.RemoveListener(_soundUIController.OpenPanel);
        if (_soundUIController != null)
            _pauseButton.onClick.RemoveListener(_buttonSoundController.PlayButtonSound);
        _pauseButton.onClick.RemoveListener(_gameService.Pause);
    }

    private void GetServices()
    {
        if (_soundUIController == null)
        _buttonSoundController = ServiceLocator.Get<ButtonSoundController>();
        if (_gameService == null)
            _gameService = ServiceLocator.Get<IGameService>();
    }
}
