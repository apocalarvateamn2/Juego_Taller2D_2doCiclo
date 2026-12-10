using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private string nextSceneName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            ChangeScene();
    }

    private void ChangeScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
            return;
        
        if(Fade.Instance != null) Fade.Instance.FadeToScene(nextSceneName);
        else SceneManager.LoadScene(nextSceneName);
        
    }
}
