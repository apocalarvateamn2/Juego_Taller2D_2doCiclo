using UnityEngine;

public class ContinueButton : MonoBehaviour
{
    [SerializeField] private GameObject continueButton;

    private void Start()
    {
        if (CheckpointManager.Instance != null)
            continueButton.SetActive(CheckpointManager.Instance.HasSavedCheckpoint());
        else
            continueButton.SetActive(false);

    }
}
