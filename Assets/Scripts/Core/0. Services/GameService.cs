using Unity.VisualScripting;
using UnityEngine;

public class GameService : IGameService
{
    public bool IsPaused { get; set; }

    public GameService(bool isPaused)
    {
        IsPaused = isPaused;
    }
    public void ChangeScene(SceneTypeSO typeSO) => typeSO.ChangeScene();
    public void Resume()
    {
        if (!IsPaused) return;
        Time.timeScale = 1.0f;
        IsPaused = false;
    }
    public void Pause()
    {
        if(IsPaused) return;
        Time.timeScale = 0.0f;
        IsPaused = true;
    }
}
