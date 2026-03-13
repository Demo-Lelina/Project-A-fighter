using UnityEngine;
using UnityEngine.SceneManagement;

public class Button_start_game : MonoBehaviour
{
    public void LoadScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
}
