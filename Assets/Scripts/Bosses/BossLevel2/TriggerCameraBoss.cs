using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class TriggerCameraBoss : MonoBehaviour
{

    [SerializeField] private CinemachineCamera cameraPlayer;
    [SerializeField] private CinemachineCamera cameraCenter;
    [SerializeField] private CinemachineCamera cameraEndBoss;
    [SerializeField] private Movement move;

    public float secondsToWait = 2f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            cameraMoveCenter();
            GetComponent<Collider2D>().enabled = false;
        }
    }

    public void cameraMoveCenter()
    {
        StartCoroutine(MoveCamera(cameraCenter));

    }

    public void cameraMoveEnd()
    {
        StartCoroutine(MoveCamera(cameraEndBoss));
    }

    IEnumerator MoveCamera(CinemachineCamera camaraObjetivo)
    {
        if (move != null) move.FreezePlayer();
        camaraObjetivo.Priority = 10;
        yield return new WaitForSeconds(secondsToWait);
        camaraObjetivo.Priority = 1;
        if (move != null) move.UnFreezePlayer();
    }
}