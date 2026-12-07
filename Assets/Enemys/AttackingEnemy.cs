using UnityEngine;

public class AttackingEnemy : MonoBehaviour
{

    [SerializeField] float DetectRadius = 5;
    [SerializeField] float DespawnRadius = 30;
    [SerializeField] float Speed = 4;

    bool FoundPlayer = false;

    PlayerOverworld player;
    Rigidbody2D rigidbody;
    public SpawnArea spawnArea;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerOverworld>();
    }

    private void FixedUpdate()
    {
        Move();
        DetectPlayer();
    }

    void Move()
    {
        if (FoundPlayer)
        {
            rigidbody.linearVelocity = (player.transform.position - transform.position).normalized * Speed;
        }
    }

    void DetectPlayer()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < DetectRadius)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, player.transform.position - transform.position, DetectRadius);
            if (hit.collider.gameObject.CompareTag("Player"))
            {
                FoundPlayer = true;
            }

        }
        else if(Vector2.Distance(transform.position, player.transform.position) > DespawnRadius)
        {
            spawnArea.enemyCount--;
            Destroy(gameObject);
        }
        else
        {
            FoundPlayer = false;
            rigidbody.linearVelocity = Vector2.zero;
        }
    }

    private void OnDrawGizmos()
    {
        if (player)
        {
            Gizmos.DrawRay(transform.position, (player.transform.position - transform.position).normalized * DetectRadius);
        }

        Gizmos.DrawWireSphere(transform.position, DetectRadius);
    }
}
