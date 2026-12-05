using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameServiceTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _resumeInput;
    [SerializeField] private InputActionReference _pauseInput;
    [SerializeField] private InputActionReference _changeSceneInput;
    [SerializeField] private SceneTypeSO _sceneTypeSO;

    private IGameService _gameService;

    private void OnEnable() => BindEvents();
    private void OnDisable() => UnbindEvents();

    private void Start()
    {
        _gameService = ServiceLocator.Get<IGameService>();
    }

    private void ResumeTest(InputAction.CallbackContext ctx)
    {
        _gameService.Resume();
    }

    private void PauseTest(InputAction.CallbackContext ctx)
    {
        _gameService.Pause();
    }

    private void ChangeSceneTest(InputAction.CallbackContext ctx)
    {
        _gameService.ChangeScene(_sceneTypeSO);
    }

    private void BindEvents()
    {
        _resumeInput.action.Enable();
        _pauseInput.action.Enable();
        _changeSceneInput.action.Enable();

        _resumeInput.action.performed += ResumeTest;
        _pauseInput.action.performed += PauseTest;
        _changeSceneInput.action.performed += ChangeSceneTest;
    }

    private void UnbindEvents()
    {
        _resumeInput.action.Disable();
        _pauseInput.action.Disable();
        _changeSceneInput.action.Disable();

        _resumeInput.action.performed -= ResumeTest;
        _pauseInput.action.performed -= PauseTest;
        _changeSceneInput.action.performed -= ChangeSceneTest;
    }
}
