using UnityEngine;

public class TriggerAppear : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] GameObject[] activatedObject;
    [SerializeField] GameObject[] desativatedObject;

    [Header("Sounds")]
    [SerializeField] private AudioSource doorAudio;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    [Header("Boss Music")]
    [SerializeField] private BossMusic bossMusic;

    private bool alreadyActivated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (alreadyActivated) return;

        if (collision.CompareTag("Player"))
        {
            alreadyActivated = true;

            foreach (GameObject obj in activatedObject)
            {
                if (obj != null)
                {
                    obj.SetActive(true);

                    if (obj.CompareTag("Door"))
                    {
                        if(doorAudio != null && closeSound != null) doorAudio.PlayOneShot(closeSound);
                    }
                      
                }
            }

            foreach (GameObject obj in desativatedObject)
            {
                if (obj != null)
                {
                    if (obj.CompareTag("Door"))
                    {
                        if(doorAudio != null && openSound != null) doorAudio.PlayOneShot(openSound);
                    }

                    obj.SetActive(false);
                }
            }

            if (bossMusic != null) bossMusic.ChangeToBossMusic();
        }
    }
}
