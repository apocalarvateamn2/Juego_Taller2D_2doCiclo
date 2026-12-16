using System.Collections;
using UnityEngine;

public class BossBehaviour : MonoBehaviour
{
    [Header("Win Conditions")]
    [SerializeField] private int requieredEnemies = 10;

    [Header("Defeat")]
    [SerializeField] private float fadeDuration;
    [SerializeField] private Spawner[] spawners;

    [Header("Music")]
    [SerializeField] private BossMusic bossMusic;
   
    private SpriteRenderer sr;
    private BossMovement movement;
    private BossCombat combat;
    private BossEffects effects;

    private CameraBossCinematic cinematic;

    private bool combatStarted = false;

    private void Awake()
    {
        movement = GetComponent<BossMovement>();

        combat = GetComponent<BossCombat>();

        effects = GetComponent<BossEffects>();

        sr = GetComponentInChildren<SpriteRenderer>();

        cinematic = GetComponent<CameraBossCinematic>();
    }

    private void Start()
    {
        movement.Initialize();
    }

    public void StartBossCombat()
    {
        if (!combatStarted)
        {
            combatStarted = true;
            StartCoroutine(StartCombat());
        }
    }

    private IEnumerator StartCombat()
    {
        while (combat.enemiesCrashed < requieredEnemies)
        {
            yield return movement.Chase();

            yield return effects.Warning(movement.Hitspot);

            yield return movement.Fall();

            bool enemyHit = combat.Crash();

            if (enemyHit)
                yield return effects.Stun();
            else
                yield return movement.WaitOnGround();

            if (combat.enemiesCrashed >= requieredEnemies)
            {
                yield return cinematic.PlayFinalCinematic();

                yield return Defeat();
                yield break;
            }
                
            yield return movement.ReturnHand();
        }
    }

    private IEnumerator BossDeath()
    {
        float timer = 0f;

        Color originalColor = sr.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            sr.color = new Color (originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }
    }

    private IEnumerator Defeat()
    {
        yield return bossMusic.ReturnToAmbientMusic();

        yield return BossDeath();

        foreach (Spawner spawner in spawners)
        {
            if(spawner != null)
                yield return spawner.DesativatedSpawner();
        }

        Destroy(gameObject);
    }

   
}
