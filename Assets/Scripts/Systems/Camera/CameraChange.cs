using Unity.Cinemachine;
using UnityEngine;

public class CameraChange : MonoBehaviour
{
    public CinemachineCamera cameraWoman;

    [Header("Sounds")]
    [SerializeField] private AudioSource originalSound;
    [SerializeField] private AudioSource radarSound;

    private float originalVolume;
    private float radarVolume;
    private bool inZone;

    private void Start()
    {
        originalVolume = originalSound.volume;
        radarVolume = radarSound.volume;

        radarSound.volume = 0;
        radarSound.loop = true;
    }

    private void Update()
    {
        originalSound.volume = Mathf.Lerp(originalSound.volume, inZone ? 0 : originalVolume, Time.deltaTime * 2);

        radarSound.volume = Mathf.Lerp(radarSound.volume, inZone ? radarVolume : 0, Time.deltaTime * 2);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inZone = true;
            cameraWoman.Priority.Value = 5;
            if (!radarSound.isPlaying) radarSound.Play();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inZone = false;
            cameraWoman.Priority.Value = -1;
        }
    }
}
