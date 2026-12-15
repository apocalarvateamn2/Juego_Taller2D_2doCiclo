using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header ("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float distance;

    [Header("Detection")]
    [SerializeField] private LayerMask obstacleMask;

    [Header("Death")]
    [SerializeField] Particles enemyParticles;
    public EnemyColor.EmyColor color;

    private Transform player;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 lastDirection = Vector2.down;
    private Animator anim;
    private EnemyAudio enemyAudio;

    private bool wasSeeingPlayer = false;
   
    private bool inLight = false;

    private bool wasInLight = false;

    private bool isOnButton = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player").transform;
        anim = GetComponent<Animator>();

        enemyAudio = GetComponent<EnemyAudio>();
    }

    private void Update()
    {
        if (OnButton()) return;

        DetectPlayer();
    }

    private void DetectPlayer()
    {
        bool canSeePlayer = !inLight && CanSeePlayer();

        if (inLight) movement = Vector2.zero;
        else if (canSeePlayer)
        {
            if (!wasSeeingPlayer) enemyAudio.PlayerDetection();
            else if (wasInLight) enemyAudio.PlayChase();

            movement = (player.position - transform.position).normalized;
        }
        else
        {
            movement = Vector2.zero;

            if (wasSeeingPlayer) enemyAudio.StopAudio();
        }

        if (!inLight) wasSeeingPlayer = canSeePlayer;

        wasInLight = inLight;

        Animation();
    }

    private bool CanSeePlayer()
    {
        Vector2 toPlayer = player.position - transform.position;

        if (toPlayer.magnitude > distance) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, toPlayer.normalized,toPlayer.magnitude, obstacleMask);

        return hit.collider == null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Light"))
        {
            inLight = true;
            enemyAudio.StopAudio();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Light"))
        {
            inLight = false;
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position +  movement * speed * Time.deltaTime);
    }

    private bool OnButton()
    {
        if (isOnButton)
        {
            movement = Vector2.zero;
            Animation();
            return true;
        }

        return false;
    }

    public void FreezeAll()
    {
        isOnButton = true;
        movement = Vector2.zero;

        enemyAudio.StopAudio();

        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    public void UnFrezzeAll()
    {
        isOnButton = false;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void Death()
    {
        Debug.Log("Death ejecutado");
        SpawnParticles();
        Destroy(gameObject);
    }

    private void SpawnParticles()
    {
        if (enemyParticles == null)
        {
            Debug.LogError("EnemyParticles no está asignado");
            return;
        }
       

        Particles newParticles = Instantiate(enemyParticles, transform.position, Quaternion.identity);

        Debug.Log("Partículas instanciadas");

        newParticles.PlayParticles();

        Destroy(newParticles.gameObject, 2f);
    }

    private void Animation()
    {
        bool isMoving = movement != Vector2.zero;

        if (isMoving)
            lastDirection = movement;

        anim.SetFloat("LastMoveX", lastDirection.x);
        anim.SetFloat("LastMoveY", lastDirection.y);
            
    }

    private void OnDrawGizmos()
    {
        if(player == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distance);

        Vector2 toPlayer = player.position - transform.position;
        if(toPlayer.magnitude <= distance)
        {
            Gizmos.color = CanSeePlayer() ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
}
