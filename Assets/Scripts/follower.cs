using UnityEngine;

public class follower : MonoBehaviour
{
    [SerializeField] float distance;

    float MoveSpeed;
    Vector2 movementDir;
    public GameObject Target;

    PlayerOverworld Player;
    Rigidbody2D rigidbody;
    Animator animator;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        Player = FindAnyObjectByType<PlayerOverworld>();
        MoveSpeed = Player.moveSpeed;
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        if (Vector2.Distance(Target.transform.position, transform.position) > distance)
        {
            movementDir = (Target.transform.position - transform.position).normalized;
            rigidbody.linearVelocity = movementDir * MoveSpeed;
        }
        else
        {
            rigidbody.linearVelocity = Vector2.zero;
        }
    }
}
