using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class TriggerCameraBoss : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera cameraPlayer;
    [SerializeField] private CinemachineCamera cameraCenter;
    [SerializeField] private CinemachineCamera cameraEndBoss;
    [SerializeField] private Movement move;

    
    public float secondsToWait = 2f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CameraMoveCenter();
            GetComponent<Collider2D>().enabled = false;
        }
    }

    private void CameraMoveCenter()
    {
        StartCoroutine(MoveCamera(cameraCenter));

    }

    public void CameraMoveEnd()
    {
        StartCoroutine(MoveCamera(cameraEndBoss));
    }

    IEnumerator MoveCamera(CinemachineCamera targetCamera)
    {
        if (move != null) move.FreezePlayer();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyMovement enemyMove = enemy.GetComponent<EnemyMovement>();

            if (enemyMove != null) enemyMove.FreezeAll();
        }

        cameraPlayer.Priority = 0;
        targetCamera.Priority = 2;

        yield return new WaitForSeconds(secondsToWait);

        targetCamera.Priority = 0;
        cameraPlayer.Priority = 1;

        if (move != null) move.UnFreezePlayer();
    }
}