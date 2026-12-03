using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraZone : MonoBehaviour
{
    [Header ("Camera")]
    [SerializeField] private CameraZoom cameraZoom;
    [SerializeField] private float zoneSize;

    [Header("LightSettings")]
    [SerializeField] private Light2D globalLight;
    [SerializeField] private bool changeGlobalLight;
    [SerializeField] private float normalIntensity;
    [SerializeField] private float darkIntensity;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            cameraZoom.SetZoom(zoneSize);

            if (changeGlobalLight && globalLight != null) globalLight.intensity = darkIntensity;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            cameraZoom.ResetZoom();

            if (changeGlobalLight && globalLight != null) globalLight.intensity = normalIntensity;
        }

    }
}
