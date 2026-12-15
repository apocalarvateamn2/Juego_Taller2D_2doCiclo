using UnityEngine;

public class PuzzleImageController : MonoBehaviour
{
    [Header("Doors")]
    [SerializeField] private GameObject[] doors;

    [Header("Images")]
    [SerializeField] private GameObject[] images;

    [SerializeField] private GameObject finalDoor;

    [Header("Sounds")]
    [SerializeField] private AudioSource doorAudio;
    [SerializeField] private AudioClip openDoor;

    private static bool[] completed;
    private bool[] doorWasActivated;

    private bool finalDoorOpened;

    private void Start()
    {
        if (completed == null || completed.Length != doors.Length)
        {
            completed = new bool[doors.Length];
        }

        doorWasActivated = new bool[doors.Length];

        for (int i = 0; i < images.Length; i++)
        {
            images[i].SetActive(completed[i]);
        }
    }

    private void Update()
    {
        for (int i = 0; i < doors.Length; i++)
        {
            if (completed[i]) continue;

            if (doors[i].activeSelf)
            {
               doorWasActivated[i] = true;
            }
            else if (doorWasActivated[i])
            {
                completed[i] = true;
                images[i].SetActive(true);
            }
        }

        CheckFinalDoor();
    }

    private void CheckFinalDoor()
    {
        for (int i = 0; i < completed.Length; i++)
        {
            if (!completed[i]) return;
        }

        if (!finalDoorOpened)
        {
            finalDoorOpened = true;

            if (doorAudio != null && openDoor != null) doorAudio.PlayOneShot(openDoor);

            finalDoor.SetActive(false);
        }
    }
}
