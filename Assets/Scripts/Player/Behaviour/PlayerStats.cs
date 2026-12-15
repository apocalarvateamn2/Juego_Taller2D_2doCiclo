using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header ("Health")]
    [SerializeField] private float maxHealth;

    [Header("Inulverability")]
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private float flashInterval = 0.15f;

    [Header ("UI")]
    [SerializeField] private Image lifebar;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fearSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float breathingDuration = 1f;

    private float currentHealth;
    private bool isInvulnerable = false;
    private bool isDying = false;


    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        maxHealth = 100f;
        currentHealth = maxHealth;
        CheckPoint();
    }

    private void Update()
    {
        float targetFill = currentHealth / maxHealth;
        lifebar.fillAmount = Mathf.Lerp(lifebar.fillAmount, targetFill, Time.deltaTime * 5);
    }

    public void HealthLoss (float damage)
    {
        if (isInvulnerable || isDying) return;

        currentHealth -= damage;
        CheckStatus();
    }

    private void CheckStatus()
    {
        if (currentHealth <= 0)
        {
            isDying = true;
            StartCoroutine(Die());
        }
        else
        {
            StartCoroutine(Invulnerability());
        }
    }

    private void CheckPoint()
    {
        if(CheckpointManager.Instance != null)
            transform.position = CheckpointManager.Instance.GetSpawnPosition(transform.position);
    }

    IEnumerator Die()
    {
        gameObject.GetComponent<Movement>().FreezePlayer();

        audioSource.Stop();
        audioSource.loop = false;

        if(deathSound != null) audioSource.PlayOneShot(deathSound);

        yield return new WaitForSeconds(1f);

        SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.enabled = false;
        }

        yield return new WaitForSeconds(0.5f);

        Restart();
    }

    IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        Color originalColor = sr.color;

        audioSource.clip = fearSound;
        audioSource.loop = true;
        audioSource.Play();

        float elapsed = 0f;

        while (elapsed < invulnerabilityDuration)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(flashInterval / 2f);

            sr.color = originalColor;
            yield return new WaitForSeconds(flashInterval / 2f);

            elapsed += flashInterval;
        }

        yield return new WaitForSeconds(breathingDuration);

        audioSource.Stop();
        audioSource.loop = false;

        sr.color = originalColor;

        isInvulnerable = false;
    }

    
    private void Restart()
    {
        SceneManager.LoadScene("Defeat");
    }
}
