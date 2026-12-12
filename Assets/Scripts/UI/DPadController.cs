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
    [Range(0.0f, 1.0f)][SerializeField] private float _alpha;

    private Vector2 _defaultPosition;
    private IGameService _gameService;

    private void Start() => Init();

    public void OnPointerDown(PointerEventData eventData)
    {
        _stickBase.position = eventData.position;
        if(!_gameService.IsPaused) _canvasGroup.alpha = _alpha;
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
        _gameService = ServiceLocator.Get<IGameService>();
        _defaultPosition = _stickBase.anchoredPosition;
        _stickBase.gameObject.SetActive(true);
        _canvasGroup.alpha = 0.0f;
    }
}
