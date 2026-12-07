using Unity.Cinemachine;
using UnityEngine;

public class CameraZonelvl201 : MonoBehaviour
{
    [SerializeField] private float zoomedSize = 2.5f;
    [SerializeField] private float zoomSpeed = 3f;

    private Camera cam;
    private float normalSize;
    private float targetSize;
    private bool isAdjusting;

    private void Start()
    {
        cam = Camera.main;
        normalSize = cam.orthographicSize;
        targetSize = normalSize;
    }

    private void Update()
    {
        if (!isAdjusting) return;

        cam.orthographicSize = Mathf.MoveTowards(
            cam.orthographicSize, targetSize, zoomSpeed * Time.deltaTime);

        if (Mathf.Approximately(cam.orthographicSize, targetSize))
            isAdjusting = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        targetSize = zoomedSize;
        isAdjusting = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        targetSize = normalSize;
        isAdjusting = true;
    }
}