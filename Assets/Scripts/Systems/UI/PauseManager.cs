using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject panelPause;
    [SerializeField] private FlashLight flashlight;

    public void PauseGame()
    {
        panelPause.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        flashlight.enabled = false;
    }

    public void ResumeGame()
    {
        panelPause.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;

        flashlight.enabled = true; 
    }
    public void Menu()
    {
        Time.timeScale = 1f;

        if (Fade.Instance != null)
            Fade.Instance.FadeToScene("Menu");
        else
            SceneManager.LoadScene("Menu");
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        string actualScene = SceneManager.GetActiveScene().name;

        if (Fade.Instance != null)
            Fade.Instance.FadeToScene(actualScene);
        else
            SceneManager.LoadScene(actualScene);
    }
}