using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class DarkZone : MonoBehaviour
{
    private static DarkZone activeZone;

    [SerializeField] private Light2D globalLight;
    [SerializeField] private float darkIntensity = 0.05f;
    [SerializeField] private float normalIntensity = 1f;
    [SerializeField] private float transitionSpeed = 1f;
    [SerializeField] private AudioSource audioSource;

    private float targetIntensity;

    private void Update()
    {
        if (activeZone != this) return;

        globalLight.intensity = Mathf.MoveTowards(
            globalLight.intensity, targetIntensity, transitionSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        activeZone = this;
        targetIntensity = darkIntensity;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (activeZone != this) return;

        StartCoroutine(DesactivatedZone());
    }

    private IEnumerator DesactivatedZone()
    {
        targetIntensity = normalIntensity;

        audioSource.Play();

        while (globalLight.intensity < normalIntensity) yield return null; 

        activeZone = null;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (activeZone == this)
            activeZone = null;
    }
}