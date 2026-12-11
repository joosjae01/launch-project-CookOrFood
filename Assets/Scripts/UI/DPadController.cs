using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;

public class DPadController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private RectTransform _stickBase;
    [SerializeField] private OnScreenStick _stick;
    [SerializeField] private CanvasGroup _canvasGroup;

    private Vector2 _defaultPosition;

    private void Start() => Init();

    public void OnPointerDown(PointerEventData eventData)
    {
        _stickBase.position = eventData.position;
        _canvasGroup.alpha = 1.0f;
        _stick.OnPointerDown(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _stick.OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _stick.OnPointerUp(eventData);
        _stickBase.anchoredPosition = _defaultPosition;
        _canvasGroup.alpha = 0.0f;
    }

    private void Init()
    {
        _defaultPosition = _stickBase.anchoredPosition;
        _stickBase.gameObject.SetActive(true);
        _canvasGroup.alpha = 0.0f;
    }
}
