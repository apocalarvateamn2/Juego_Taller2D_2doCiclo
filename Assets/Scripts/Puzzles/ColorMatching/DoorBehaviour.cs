using System.Collections;
using UnityEngine;

public class DoorBehaviour : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private Buttons[] requiredButtons;
    [SerializeField] private GameObject door;

    [Header("Sounds")] 
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private bool wasOpen;

    private float doorDelay = 0.5f;

    private Coroutine doorCoroutine;

    private void Start()
    {
        wasOpen = AllButtons();
        door.SetActive(!wasOpen);
    }
    private void Update()
    {
        bool isOpen = AllButtons();

        if(isOpen != wasOpen)
        {
            if (doorCoroutine != null) StopCoroutine(doorCoroutine);

            audioSource.PlayOneShot(isOpen ? openSound : closeSound);

            doorCoroutine = StartCoroutine(DoorDelay(isOpen));

            wasOpen = isOpen;
        }
    }

    private IEnumerator DoorDelay(bool isOpen)
    {
        yield return new WaitForSeconds(doorDelay);

        door.SetActive(!isOpen);

        doorCoroutine = null;
    }
    private bool AllButtons()
    {
        if (requiredButtons.Length == 0) return false;

        foreach (Buttons button in requiredButtons)
        {
            if (button == null || !button.isOnButton) return false;
        }

        return true;
    }
}
