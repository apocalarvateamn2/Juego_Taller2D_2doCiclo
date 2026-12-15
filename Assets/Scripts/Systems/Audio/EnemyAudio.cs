using System.Collections;
using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("AudioSource")]
    [SerializeField] private AudioSource audioSource;

    [Header("Sounds")]
    [SerializeField] private AudioClip[] sounds;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float detectionVolume;

    [Range(0f, 1f)]
    [SerializeField] private float chaseVolume;


    [Range(0f, 1f)]
    [SerializeField] private float deathVolume;

    private Coroutine detection;
    private Coroutine fade;


    private void StopCoroutines()
    {
        if (detection != null)
        {
            StopCoroutine(detection);
            detection = null;
        }

        if (fade != null)
        {
            StopCoroutine(fade);
            fade = null;
        }
    }
    private void PlayLoop(int index)
    {
        StopCoroutines();

        if (audioSource.clip != sounds[index] || !audioSource.isPlaying)
        {
            audioSource.Stop();
            audioSource.clip = sounds[index];
            audioSource.volume = 0;
            audioSource.loop = true;
            audioSource.Play();
        }
  
        fade = StartCoroutine(ChangeVolume(chaseVolume));
    }

    public void PlayerDetection()
    {
        StopCoroutines();
        detection = StartCoroutine(DetectionSequence());
    }

    public void PlayChase()
    {
        PlayLoop(1);
    }

    public void PlayDeath()
    {
        StopAllCoroutines();

        AudioSource.PlayClipAtPoint(sounds[2], transform.position, deathVolume);
    }
    public void StopAudio()
    {
        StopCoroutines();

        if (audioSource.isPlaying) fade = StartCoroutine(ChangeVolume(0f));
    }

    private IEnumerator DetectionSequence()
    {
        audioSource.Stop();
        audioSource.loop = false;

        audioSource.clip = sounds[0];
        audioSource.volume = detectionVolume;
        audioSource.Play();

        yield return new WaitForSeconds(sounds[0].length);

        detection = null;
        PlayChase();
    }

    private IEnumerator ChangeVolume(float targetVolume)
    {

        float startVolume = audioSource.volume;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, time / fadeDuration);

            yield return null;
        }

        audioSource.volume = targetVolume;
        fade = null;

        if(targetVolume == 0f)
        {
            audioSource.Stop();
            audioSource.loop = false;
        }
    }
}
