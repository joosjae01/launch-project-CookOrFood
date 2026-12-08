using UnityEngine;
using UnityEngine.UI;

public class ReactiveTapController : MonoBehaviour
{
    [SerializeField] private NestedScrollUIController _uiController;

    [SerializeField] private RectTransform[] _buttonRects;
    [SerializeField] private RectTransform[] _buttonIconRects;
    [SerializeField] float _activeScale;
    [SerializeField] float _activeIconPivot;
    [SerializeField] float _lerpSpeed;

    private void Awake() => CacheComponents();
    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();

    [Range(0, 2)] public int _index;

    private RectTransform _tapParentRect;

    public void SetActiveTab(int index) => _index = index;
    private void LateUpdate() => ChangeTap();
    private void BindEvents()
    {
        int count = 0;

        foreach (RectTransform button in _buttonRects)
        {
            int index = count;

            button.GetComponent<Button>().onClick.AddListener(
                () =>
                {
                    SetActiveTab(index);
                    _uiController.SetActiveScreen(index);
                }
                );

            count ++;
        }
    }

    private void UnbindEvents()
    {
        foreach(RectTransform button in _buttonRects)
        {
            button.GetComponent<Button>().onClick.RemoveAllListeners();
        }
    }
    private void ChangeTap()
    {
        float time = _lerpSpeed * Time.deltaTime;
        float unit = _tapParentRect.rect.width / (_buttonRects.Length + 1);

        for (int i = 0; i < _buttonRects.Length; i++)
        {
            float targetWidth = unit;
            float targetPivot = 0.0f;
            float targetScale = 1f;

            if (i == _index)
            {
                targetWidth = unit * 2;
                targetPivot = _activeIconPivot;
                targetScale = _activeScale;
            }

            Vector2 size = _buttonRects[i].sizeDelta;
            size.x = Mathf.Lerp(size.x, targetWidth, time);
            _buttonRects[i].sizeDelta = size;

            Vector2 position = _buttonIconRects[i].anchoredPosition;
            position.y = Mathf.Lerp(position.y, targetPivot, time);
            _buttonIconRects[i].anchoredPosition = position;

            float scale = Mathf.Lerp(_buttonIconRects[i].localScale.x, targetScale, time);
            _buttonIconRects[i].localScale = new Vector3(scale, scale, 1);
        }
    }

    private void CacheComponents()
    {
        _tapParentRect = GetComponent<RectTransform>();
    }
}
