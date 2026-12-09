using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayController : MonoBehaviour
{

public void OnBackClick()
    {
        SceneManager.LoadScene("StartScene");
    }

public void ExitOnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
Application.Quit();
    }
}