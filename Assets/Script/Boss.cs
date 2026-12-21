using UnityEngine;

public class Boss : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform player;
    float chaseRange = 8f;
    float speed = 2f;
    float attackRange = 0.8f;

    private float timer;
    public float attackCooldown = 3f;
    private Animator animator;
    Player PlayerHP;

    private bool isChasing = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        // 追跡開始
        if (!isChasing && distance < chaseRange)
        {
            isChasing = true;
        }
        // 追跡終了
        else if (isChasing && distance > chaseRange + 1f)
        {
            isChasing = false;
        }
        bool isMoving = false;
        if (isChasing && distance > attackRange)
        {
            Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
            Vector3 direction = (target - transform.position).normalized;

            transform.position += direction * speed * Time.deltaTime;
            transform.LookAt(target);

            isMoving = true; 
        }
    }
}
