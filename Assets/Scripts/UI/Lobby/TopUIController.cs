using UnityEngine;
using UnityEngine.UI;

public class TopUIController : MonoBehaviour
{
    [SerializeField] private Button _settingButton;
    [SerializeField] private SoundUIController _soundOptionPanel;
    
    private ButtonSoundController  _buttonSoundController;

    private void OnEnable()
    {
        GetServices();
        BindEvents();
    }

    private void Start()
    {
        
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    private void BindEvents()
    {
        _settingButton.onClick.AddListener(_soundOptionPanel.OpenPanel);
        _settingButton.onClick.AddListener(() => _buttonSoundController.PlayButtonSound());
    }

    private void UnbindEvents()
    {
        _settingButton.onClick.RemoveListener(_soundOptionPanel.OpenPanel);
        _settingButton.onClick.RemoveAllListeners();
    }

    private void GetServices()
    {
        if (_buttonSoundController == null)
        _buttonSoundController = ServiceLocator.Get<ButtonSoundController>();
    }
    
}
