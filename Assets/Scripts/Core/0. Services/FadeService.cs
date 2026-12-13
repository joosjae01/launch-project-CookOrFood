using System.Collections;
using UnityEngine;

public class FadeService : MonoBehaviour, IFadeService
{
    [SerializeField] private GameObject _fadePrefab;
    [SerializeField] private float _smooth;
    private IGameService _gameService;
    private CanvasGroup _canvasGroup;
    private Coroutine _fadeRoutine;

    private void Awake()
    {
        Init();
        Register();
    }
    private void Start() => GetServices();
    private void OnDestroy() => Unregister();

    public bool IsFadeIn { get; private set; }

    public void FadeIn()
    {
        if (IsFadeIn) return;
        IsFadeIn = true;
        StopCurrentRoutine();
        _fadeRoutine = StartCoroutine(FadeInRoutine());
    }

    public void FadeIn(float sec)
    {
        if (IsFadeIn) return;
        IsFadeIn = true;
        StopCurrentRoutine();
        _fadeRoutine = StartCoroutine(FadeInOutRoutine(sec));
    }

    public void FadeOut()
    {
        if (!IsFadeIn) return;
        IsFadeIn = false;
        StopCurrentRoutine();
        _fadeRoutine = StartCoroutine(FadeOutRoutine());
    }

    public void FadeOut(float sec)
    {
        if (IsFadeIn) return;
        IsFadeIn = true;
        _canvasGroup.alpha = 1.0f;
        StopCurrentRoutine();
        _fadeRoutine = StartCoroutine(FadeInOutRoutine(sec));
    }

    private void StopCurrentRoutine()
    {
        if (_fadeRoutine == null) return;
        StopCoroutine(_fadeRoutine);
        _fadeRoutine = null;
    }

    private void GetServices()
    {
        _gameService = ServiceLocator.Get<IGameService>();
    }

    private void Register()
    {
        ServiceLocator.Register<IFadeService>(this);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<IFadeService>(this);
    }

    private void Init()
    {
        _canvasGroup = Instantiate(_fadePrefab, transform).GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0.0f;
    }

    private IEnumerator FadeInRoutine()
    {
        float _alpha = _canvasGroup.alpha;
        if (_gameService == null) GetServices();
        _gameService.Pause();

        while (_alpha < 1.0f)
        {
            _alpha += _smooth;
            if (_alpha >= 1.0f) _alpha = 1.0f;
            _canvasGroup.alpha = _alpha;
            yield return WaitCache.GetWaitRealTime(_smooth);
        }

        _fadeRoutine = null;
    }

    private IEnumerator FadeOutRoutine()
    {
        float _alpha = _canvasGroup.alpha;

        while (_alpha > 0.0f)
        {
            _alpha -= _smooth;
            if (_alpha <= 0.0f)
            {
                _alpha = 0.0f;
                _canvasGroup.alpha = _alpha;
                break;
            }
            _canvasGroup.alpha = _alpha;
            yield return WaitCache.GetWaitRealTime(_smooth);
        }

        if (_gameService == null) GetServices();
        _gameService.Resume();
        _fadeRoutine = null;
    }

    private IEnumerator FadeInOutRoutine(float _delay)
    {
        Coroutine routine = StartCoroutine(FadeInRoutine());
        yield return WaitCache.GetWaitRealTime(_delay);

        if(routine != null) StopCoroutine(routine);

        _fadeRoutine = StartCoroutine(FadeOutRoutine());
        IsFadeIn = false;
    }
}
