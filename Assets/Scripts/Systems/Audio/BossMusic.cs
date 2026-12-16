using UnityEngine;
using System.Collections;

public class BossMusic : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioSource ambientMusic;
    [SerializeField] private AudioSource bossMusic;
    [SerializeField] private float musicFadeDuration = 2f;

    private float ambientVolume;
    private float bossVolume;

    private void Awake()
    {
        ambientVolume = ambientMusic.volume;
        bossVolume = bossMusic.volume;

        bossMusic.volume = 0f;
    }

    public void ChangeToBossMusic()
    {
        StopAllCoroutines();

        bossMusic.volume = 0f;

        bossMusic.Play();
        StartCoroutine(ChangeMusic(ambientMusic.volume, 0f, 0f, bossVolume));
    }

    private IEnumerator ChangeMusic(float ambientStart, float ambientEnd, float bossStart, float bossEnd)
    {
        float timer = 0f;

        while (timer < musicFadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / musicFadeDuration;

            ambientMusic.volume = Mathf.Lerp(ambientStart, ambientEnd, progress);
            bossMusic.volume = Mathf.Lerp(bossStart, bossEnd, progress);

            yield return null;
        }

        ambientMusic.volume = ambientEnd;
        bossMusic.volume = bossEnd;
    }

    public IEnumerator ReturnToAmbientMusic()
    {
        StopAllCoroutines();

        if (!ambientMusic.isPlaying) ambientMusic.Play();

        yield return ChangeMusic(ambientMusic.volume, ambientVolume, bossMusic.volume, 0f);
        bossMusic.Stop();
    }
}

