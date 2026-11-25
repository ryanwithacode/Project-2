using UnityEngine;
using UnityEngine.SceneManagement;
public class StartMenuController : MonoBehaviour
{
public void OnStartClick()
    {
        SceneManager.LoadScene("SampleScene");
    }

public void SettingsOnClick()
    {
        SceneManager.LoadScene("SettingsScene");
    }

public void ExitOnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
Application.Quit();
    }
}
