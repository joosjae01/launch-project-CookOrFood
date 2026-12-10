using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ChapterUIController : MonoBehaviour
{
    [SerializeField] private Button _chapterStartButton;
    [SerializeField] private Image _chapterImage;
    [SerializeField] private SceneTypeSO _sceneTypeSO;

    private IGameService _gameService;

    private void OnEnable() => BindEvents();
    private void Start() => GetServices();
    private void OnDisable() => UnbindEvents();

    private void GetServices()
    {
        _gameService = ServiceLocator.Get<IGameService>();
    }

    // TODO : 추후 챕터 정보 넘겨주는 로직 수행 할 것
    // 스폰 몬스터 세팅
    // 챕터 이미지 세팅
    // 이전, 다음 챕터 버튼 연동

    private void BindEvents()
    {
        _chapterStartButton.onClick.AddListener(
            () =>
            {
                _gameService.ChangeScene(_sceneTypeSO);
            }
            );
    }

    private void UnbindEvents()
    {
        _chapterStartButton.onClick.RemoveAllListeners();
    }
}
