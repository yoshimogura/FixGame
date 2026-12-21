using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;
    float chaseRange = 8f;
    float speed = 2f;
    float attackRange = 0.8f;

    private float timer;
    public float attackCooldown = 3f;
    private Animator animator;
    Player PlayerHP;
    private Rigidbody rb;
    float knockbackForce = 3f;      // 横に吹っ飛ぶ強さ
    float knockbackUpForce = 1f;    // 上に少し浮かせる強さ
    float knockbackDuration = 5f; // 吹っ飛んでから動き出すまでの時間
    private bool isKnockback = false;
    private float knockbackTimer = 0f;

    private bool isChasing = false;
    bool isDead;

    void Start()
    {
        
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    
    // もしインスペクターで未設定なら、名前やタグで自動でPlayerを探す
    if (player == null)
    {
        GameObject p = GameObject.Find("Player");
        if (p != null) player = p.transform;
    }
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }
        if (!isKnockback)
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

            // 移動判定い
            bool isMoving = false;

            // 追跡中かつ攻撃範囲外なら移動
            if (isChasing && distance > attackRange)
            {
                Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
                Vector3 direction = (target - transform.position).normalized;

                transform.position += direction * speed * Time.deltaTime;
                transform.LookAt(target);

                isMoving = true; 
            }

            // AnimatorのBoolパラメータを更新
            if (animator != null)
            {
                animator.SetBool("isWalking", isMoving);
            }

            // 攻撃処理
            if (distance <= attackRange)
            {
                timer += Time.deltaTime;

                if (timer >= attackCooldown)
                {
                    Attack();
                    timer = 0f;
                }
            }
            else
            {
                timer = attackCooldown;
            }
        }
    }

    void Attack()
    {
        //Debug.Log("攻撃した");
        PlayerHP = GameObject.Find("Player").GetComponent<Player>();

        if (PlayerHP != null)
        {
            PlayerHP.hp -= 5;
        }
    }
    public void Damage(){
        if (rb != null && player != null)
        {
            isDead=false;
            // ノックバック開始
            isKnockback = true;
            knockbackTimer = knockbackDuration;

            // プレイヤーから離れる向き（後ろ方向）を計算
            Vector3 knockbackDir = (transform.position - player.position).normalized;
            knockbackDir.y = 0f; // 上下方向をいったんリセット

            // 連続で当たったときに吹っ飛びが加速しすぎないよう、今の速度をリセット
            rb.linearVelocity = Vector3.zero; // 古いUnityの場合は rb.velocity = Vector3.zero;

            // 斜め上に吹っ飛ばす力を加える
            Vector3 force = knockbackDir * knockbackForce + Vector3.up * knockbackUpForce;
            rb.AddForce(force, ForceMode.Impulse);
        }
              
              Destroy(this.gameObject,1.0f); // 敵を倒す

    }
}