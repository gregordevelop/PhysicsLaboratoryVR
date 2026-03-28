using UnityEngine;
using UnityEngine.SceneManagement;

public class VRMenuManager : MonoBehaviour
{
    public void LoadDoswiadczenie1()
    {
        SceneManager.LoadScene("Pendulum");
    }

    public void LoadDoswiadczenie2()
    {
        SceneManager.LoadScene("Spring");
    }

    public void LoadDoswiadczenie3()
    {
        SceneManager.LoadScene("Ramp");
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
