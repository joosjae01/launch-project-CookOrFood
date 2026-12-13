public interface IFadeService
{
    public bool IsFadeIn { get; }
    public void FadeIn();
    public void FadeIn(float sec);
    public void FadeOut();
    public void FadeOut(float sec);
    
}
