using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header ("BossReferences")]
    [SerializeField] private Transform player;
    [SerializeField] private FlashLight flashLight;
    [SerializeField] private GameObject boomSangre;
    [SerializeField] private GameObject bossObject;
    [SerializeField] private GameObject doorDead;
  
    [Header ("Boss Mechanics")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float growing;
    [SerializeField] private float maxSize;

    [Header("Defeat")]
    [SerializeField] private Spawner[] spawners;

    [Header("Cameras")]
    [SerializeField] private TriggerCameraBoss cameraEnd;
    [SerializeField] private CameraShake cameraShake;

    [Header("Timers")]
    [SerializeField] private float warningTime;
    [SerializeField] private float shakeTimer;

    [Header("Music")]
    [SerializeField] private BossMusic bossMusic;
   
    private bool isDead = false;
    private bool onAlert;
    private float shakeCounter;
    private SpriteRenderer sr;
    private Animator anim;

    private void Awake()
    {
        sr = bossObject.GetComponent<SpriteRenderer>();
        anim = bossObject.GetComponent<Animator>();
    }

    private void Update()
    {
        if (isDead) return;

        MovementBoss();

        if (onAlert) WarningBoss();
    }

    private void MovementBoss()
    {
        if (flashLight.IsOn)
        {
            anim.SetBool("Walk", true);
            Vector2 direction = player.position - transform.position;

            float angle = Vector2.SignedAngle(Vector2.down, direction);
            transform.rotation = Quaternion.Euler(0,0,angle);

            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        else anim.SetBool("Walk", false);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if(collision.gameObject.CompareTag("Player")) anim.SetTrigger("Eat");

        if (collision.gameObject.CompareTag("Enemy"))
        {
            anim.SetTrigger("Eat");

            if (collision.gameObject.TryGetComponent<EnemyMovement>(out EnemyMovement enemy)) enemy.Death();
            else Destroy(collision.gameObject);

            GrowBoss();
            CheckWarning();
            CheckDeath();
        }
    }

    private void GrowBoss()
    {
        transform.localScale += new Vector3(growing, growing, 0f);
    }

    private void CheckWarning()
    {
        if (!onAlert && transform.localScale.x >= maxSize * warningTime) onAlert = true;
    }

    private void WarningBoss()
    {
        WarningColor(Time.time);
        ShakeWarning();
    }

    private void WarningColor(float t)
    {
        float bright = Mathf.PingPong(t * 3f, 1f);

        sr.color = Color.Lerp(Color.white, Color.red, bright);
    }

    private void ShakeWarning()
    {
        shakeCounter += Time.deltaTime;

        if(shakeCounter >= shakeTimer)
        {
            cameraShake.ShakeCamera();
            shakeCounter = 0;

            UpdateShakeSpeed();
        }
    }

    private void UpdateShakeSpeed()
    {
        if (transform.localScale.x >= maxSize * 0.95f) shakeTimer = 1f;
        else if (transform.localScale.x >= maxSize * 0.85f) shakeTimer = 1.4f;
    }

    private void CheckDeath()
    {
        if (transform.localScale.x >= maxSize) Death();
    }
    private void Death()
    {
        if (isDead) return;

        isDead = true;

        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        Instantiate(boomSangre, transform.position, Quaternion.identity);

        bossObject.SetActive(false);

        yield return new WaitForSeconds(1);

        cameraEnd.CameraMoveEnd();

        yield return new WaitForSeconds(2);

        StartCoroutine(Defeat());
    }
    private IEnumerator Defeat()
    {
        yield return bossMusic.ReturnToAmbientMusic();

        foreach (Spawner spawner in spawners)
        {
            if (spawner != null) yield return spawner.DesativatedSpawner();
        }

        doorDead.SetActive(false);
    }
}