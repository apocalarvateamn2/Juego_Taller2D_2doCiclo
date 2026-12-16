using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Fade : MonoBehaviour
{
    public static Fade Instance;

    [Header ("Fade")]
    [SerializeField] private GameObject fadePrefab;
    [SerializeField] private float fadeSpeed;

    [Header("Audio")]
    [SerializeField] private float audioFadeDuration = 1.5f;
    private CanvasGroup group;
    private string sceneToLoad;
    private bool isFading = false;

    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; ;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    private void Start()
    {
        GameObject panel = Instantiate(fadePrefab, transform);

        group = panel.GetComponentInChildren<CanvasGroup>();

        StartCoroutine(FadeIn());
    }

    public void FadeToScene(string sceneName)
    {
        if (isFading) return;

        sceneToLoad = sceneName;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        group.alpha = 1;

        while (group.alpha > 0)
        {
            group.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        group.alpha = 0;
        isFading = false;
    }

    IEnumerator FadeOut()
    {
        isFading = true;
        group.alpha = 0;

        AudioSource audioSource = FindAnyObjectByType<AudioSource>();

        Coroutine audioFade = null;

        if (audioSource != null) audioFade = StartCoroutine(FadeAudio(audioSource));

        while (group.alpha < 1)
        {
            group.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        group.alpha = 1;

        if (audioFade != null) yield return audioFade;

        AudioListener.pause = false;

        SceneManager.LoadScene(sceneToLoad);

        yield return null;

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeAudio(AudioSource audioSource)
    {
        float startVolume = audioSource.volume;
        float timer = 0;

        while (timer <= audioFadeDuration)
        {
            timer += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / audioFadeDuration);

            yield return null;
        }

        audioSource.volume = 0f;
    }
}
