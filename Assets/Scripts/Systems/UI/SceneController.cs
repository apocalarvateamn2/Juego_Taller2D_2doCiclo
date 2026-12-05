using UnityEngine;

public class SceneController : MonoBehaviour
{
    public void Play()
    {
        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.ResetCheckpoint();

        Fade.Instance.FadeToScene("Nivel 01 test01");
    }

    public void Continue()
    {
        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.FadeToLastSavedScene();
    }

    public void Restart()
    {
        if(CheckpointManager.Instance != null)
        CheckpointManager.Instance.FadeToLastSavedScene();
    }

    public void Credits()
    {
        Fade.Instance.FadeToScene("Credits");
    }
    public void Menu()
    {
        Fade.Instance.FadeToScene("Menu");
    }
}
