using Unity.Cinemachine;
using UnityEngine;
using System.Collections;

public class CameraBossCinematic : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private CinemachineCamera cinematicCamera;
    [SerializeField] private CinemachineCamera finalCamera;

    [Header("CinematicElements")]
    [SerializeField] private Transform centerZoneTarget;
    [SerializeField] private GameObject door;

    [Header("Effects")]
    [SerializeField] private CameraShake shake;
    [SerializeField] private Particles particle;
    [SerializeField] private AudioSource openDoor;
    [SerializeField] private AudioSource handImpact;

    private BossBehaviour bossBehaviour;
    private BossMovement bossMovement;
    private BossEffects bossEffects;
    private Movement move;
    private bool triggered = false;
    private bool finalCinematic = false;
    private float finalCameraDuration = 1.5f;



    private void Awake()
    {
        bossBehaviour = GetComponent<BossBehaviour>();
        bossMovement = GetComponent<BossMovement>();
        bossEffects = GetComponent<BossEffects>();
        move = FindAnyObjectByType<Movement>(); 
    }

    public void TriggerCinematic()
    {
        if (!triggered)
        {
            triggered = true;
            StartCoroutine(PlayInitialCinematic());
        }
    }

    private IEnumerator PlayInitialCinematic()
    {
        move.FreezePlayer();

        if (cinematicCamera != null && playerCamera != null)
            cinematicCamera.Priority = 2;
          
        yield return new WaitForSeconds(0.5f);

        if(bossEffects != null && centerZoneTarget != null)
            yield return bossEffects.Warning(centerZoneTarget.position);

        if (bossMovement != null && centerZoneTarget != null)
        {
            if (handImpact != null) handImpact.Play();

            yield return bossMovement.FallAtPositionCinematic(centerZoneTarget.position, 70f);

            if (particle != null)
            {
                particle.transform.position = centerZoneTarget.position;
                particle.PlayParticles();
            }
        }

        if (shake != null) shake.ShakeCamera();

        yield return new WaitForSeconds(0.4f);

        if (bossMovement != null)
            yield return bossMovement.ReturnHand();

        if (cinematicCamera != null && playerCamera != null)
            cinematicCamera.Priority = 0;
            
        move.UnFreezePlayer();

        yield return new WaitForSeconds(0.5f);

        if (bossBehaviour != null)
            bossBehaviour.StartBossCombat();
    }

    public IEnumerator PlayFinalCinematic()
    {
        if (finalCinematic)
            yield break;

        finalCinematic = true;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyMovement enemymove = enemy.GetComponent<EnemyMovement>();

            if (enemy != null)
                enemymove.FreezeAll();
        }

        if (move != null) move.FreezePlayer();

        if (playerCamera != null) playerCamera.Priority = 0;

        if (finalCamera != null) finalCamera.Priority = 2;

        yield return new WaitForSeconds(1.5f);

        if (openDoor != null) openDoor.Play();

        door.SetActive(false);

        yield return new WaitForSeconds(finalCameraDuration);

        if (finalCamera != null) finalCamera.Priority = 0;

        if (playerCamera != null) playerCamera.Priority = 1;

        if (move != null) move.UnFreezePlayer();
    }
}
