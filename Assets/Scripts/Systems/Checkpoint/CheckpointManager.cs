using UnityEngine;
using UnityEngine.SceneManagement;
public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance; //guarda referencia global 

    private Vector2 checkpointPosition;
    private string checkpointScene;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadCheckpoint();
        }
        else
            Destroy(gameObject);
    }

    public void SaveCheckPoint(Vector2 position)
    {
        checkpointPosition = position;
        checkpointScene = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetFloat("CheckpointX", checkpointPosition.x);
        PlayerPrefs.SetFloat("CheckpointY", checkpointPosition.y);
        PlayerPrefs.SetString("CheckpointScene", checkpointScene);
        PlayerPrefs.Save();
    }

    private void LoadCheckpoint()
    {
        if (PlayerPrefs.HasKey("CheckpointScene"))
        {
            checkpointPosition.x = PlayerPrefs.GetFloat("CheckpointX");
            checkpointPosition.y = PlayerPrefs.GetFloat("CheckpointY");
            checkpointScene = PlayerPrefs.GetString("CheckpointScene");
        }
    }

    public Vector2 GetSpawnPosition(Vector2 initialPosition)
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (checkpointScene == currentScene && !string.IsNullOrEmpty(checkpointScene))
            return checkpointPosition;

        return initialPosition;
    }

    public void FadeToLastSavedScene()
    {
        if(string.IsNullOrEmpty(checkpointScene)) return;

        if(Fade.Instance != null)
            Fade.Instance.FadeToScene(checkpointScene);
        else
            SceneManager.LoadScene(checkpointScene);
    }

    public bool HasSavedCheckpoint()
    {
        return PlayerPrefs.HasKey("CheckpointScene");
    }

    public void ResetCheckpoint()
    {
        checkpointPosition = Vector2.zero;
        checkpointScene = null;

        PlayerPrefs.DeleteKey("CheckpointScene");
        PlayerPrefs.DeleteKey("CheckpointX");
        PlayerPrefs.DeleteKey("CheckpointY");
        PlayerPrefs.Save();
    }
}