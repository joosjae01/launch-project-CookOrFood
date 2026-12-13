using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreditUIController : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    private ButtonSoundController _buttonSound;

    private void Awake() => Deactive();
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();

    private void BindEvents()
    {
        GetServices();
        _closeButton.onClick.AddListener(Deactive);
        _closeButton.onClick.AddListener(() => _buttonSound.PlayButtonSound());
    }

    private void UnbindEvents()
    {
        _closeButton.onClick.RemoveAllListeners();
    }
    
    private void GetServices()
    {
        if(_buttonSound == null)
        _buttonSound = ServiceLocator.Get<ButtonSoundController>();
    }

    private void Deactive() => gameObject.SetActive(false);
}
