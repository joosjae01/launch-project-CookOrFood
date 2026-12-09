public interface IGameService
{
    public bool IsPaused { get; set; }
    public void ChangeScene(SceneTypeSO typeSO);
    public void Resume();
    public void Pause();
}