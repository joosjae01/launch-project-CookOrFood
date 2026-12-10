using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NestedScrollUIController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform _parentRect;
    [SerializeField] private ReactiveTapController _uiController;
    [SerializeField] private Scrollbar _scrollbar;
    [SerializeField] private RectTransform[] _screens;
    [SerializeField] private float _scrollOffset;

    private int _size, _targetIndex;

    private float[] _pos;
    private float _targetPos, _currentPos, _distance;

    private bool _isDrag;

    private void Start() => Init();
    private void Update() => Scroll();

    private void Scroll()
    {
        if (!_isDrag) _scrollbar.value = Mathf.Lerp(_scrollbar.value, _targetPos, 0.1f);
    }

    public void SetActiveScreen(int index)
    {
        _targetIndex = index;
        _targetPos = _pos[_targetIndex];
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _currentPos = SetPosition();
    }

    public void OnDrag(PointerEventData eventData)
    {
        _isDrag = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDrag = false;
        _targetPos = SetPosition();

        if(_currentPos == _targetPos)
        {
            if(eventData.delta.x > _scrollOffset && _currentPos - _distance >= 0)
            {
                --_targetIndex;
                _uiController.SetActiveTab(_targetIndex);
                _targetPos = _currentPos - _distance;
            }

            else if(eventData.delta.x < -_scrollOffset && _currentPos + _distance <= 1.01f)
            {
                ++_targetIndex;
                _uiController.SetActiveTab(_targetIndex);
                _targetPos = _currentPos + _distance;
            }
        }
    }

    private void Init()
    {
        _targetIndex = 0;
        foreach(RectTransform rect in _screens)
        {
            rect.sizeDelta = _parentRect.sizeDelta;
        }


        _size = _screens.Length;
        _distance = 1.0f / (_size - 1.0f);
        _pos = new float[_size];
        for (int i = 0; i < _size; i++)
        {
            _pos[i] = _distance * i;
        }
    }

    private float SetPosition()
    {
        for(int i = 0; i < _size; i++)
        {
            if(_scrollbar.value < _pos[i] + _distance * 0.5f && _scrollbar.value > _pos[i] - _distance * 0.5f)
            {
                _targetIndex = i;
                _uiController.SetActiveTab(_targetIndex);
                return _pos[i];
            }
        }

        return 0;
    }
}
