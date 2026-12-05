using UnityEngine;

public class GameService : IGameService
{
    public void ChangeScene(SceneTypeSO typeSO) => typeSO.ChangeScene();
    public void Resume() => Time.timeScale = 1.0f;
    public void Pause() => Time.timeScale = 0.0f;
}
