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

        flashlight.enabled = false;
    }

    public void ResumeGame()
    {
        panelPause.SetActive(false);
        Time.timeScale = 1f;

        flashlight.enabled = true; 
    }
    public void Menu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    public void Restart()
    {
        string actualScene = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene(actualScene);
    }
}