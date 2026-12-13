using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreditUIController : MonoBehaviour
{
    [SerializeField] private Button _closeButton;

    private void Awake() => Deactive();
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();

    private void BindEvents()
    {
        _closeButton.onClick.AddListener(Deactive);
    }

    private void UnbindEvents()
    {
        _closeButton.onClick.RemoveListener(Deactive);
    }

    private void Deactive() => gameObject.SetActive(false);
}
