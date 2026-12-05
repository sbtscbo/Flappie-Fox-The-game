using UnityEngine;
using UnityEngine.SceneManagement;
public class LogicScriptMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
        SceneManager.LoadScene("MainGame");
    }
}
