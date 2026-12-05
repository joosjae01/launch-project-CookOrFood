using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneTypeSO", menuName = "Scriptable Objects/EnumSO/SceneTypeSO")]
public class SceneTypeSO : ScriptableObject
{
    public string SceneName;
    public void ChangeScene() => SceneManager.LoadScene(SceneName);
}
