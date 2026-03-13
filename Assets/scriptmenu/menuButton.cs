using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    public string sceneName;

    void OnMouseDown()
    {
        if(sceneName != "")
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}