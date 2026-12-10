using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void Play()
    {
        if (CheckpointManager.Instance != null) CheckpointManager.Instance.ResetCheckpoint();

        Fade.Instance.FadeToScene("Nivel 01 test01");
    }

    public void Continue()
    {
        if (CheckpointManager.Instance != null) CheckpointManager.Instance.FadeToLastSavedScene();
    }

    public void Restart()
    {
        if(CheckpointManager.Instance != null) CheckpointManager.Instance.FadeToLastSavedScene();
    }

    public void Credits()
    {
        if (Fade.Instance != null) Fade.Instance.FadeToScene("Credits");
        else SceneManager.LoadScene("Credits");
    }
    public void Menu()
    {
        if (Fade.Instance != null) Fade.Instance.FadeToScene("Menu");
        else SceneManager.LoadScene("Menu");

    }
}
