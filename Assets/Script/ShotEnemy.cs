using UnityEngine;

public class ShotEnemy : MonoBehaviour
{
    [Header("参照")]
    public Transform player;          // プレイヤーのTransform
    public GameObject bulletPrefab;   // 発射する弾のプレハブ
    public Transform spawnPoint;      // 弾の出現位置

    [Header("攻撃設定")]
    public float attackInterval = 3f; // 攻撃のインターバル（秒）
    public float detectionRange = 11f;// プレイヤーを感知する距離
    public float playerHeightOffset = 1.0f; // ★プレイヤーの狙う高さのオフセット

    private float timer = 0f;
    float knockbackForce = 3f;      // 横に吹っ飛ぶ強さ
    float knockbackUpForce = 1f;    // 上に少し浮かせる強さ
    float knockbackDuration = 5f; // 吹っ飛んでから動き出すまでの時間
    private bool isKnockback = false;
    private float knockbackTimer = 0f;

    private bool isChasing = false;
    bool isDead;
    public Rigidbody rb;

    void Update()
    {
        if (isDead)
        {
            return;
        }
        if (!isKnockback)
        {
        if (player == null) return;

        // プレイヤーとの距離を計算
        float distance = Vector3.Distance(transform.position, player.position);

        // プレイヤーが射程内にいる場合
        if (distance <= detectionRange)
        {
            // 1. プレイヤーの狙う位置（足元 + 高さオフセット）を計算
            Vector3 targetPosition = player.position + Vector3.up * playerHeightOffset;

            // 2. 敵本体は水平方向だけプレイヤーに向ける（体が上下に傾くのを防ぐため）
            Vector3 lookAtBodyPos = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            transform.LookAt(lookAtBodyPos);

            // 3. 弾の発射口（spawnPoint）があれば、発射口自体をプレイヤーの高さへ向ける
            if (spawnPoint != null)
            {
                spawnPoint.LookAt(targetPosition);
            }

            // タイマーを加算して攻撃
            timer += Time.deltaTime;
            if (timer >= attackInterval)
            {
                Shoot(targetPosition);
                timer = 0f;
            }
        }
    }

    void Shoot(Vector3 targetPosition)
    {
        if (bulletPrefab == null) return;

        // 発射位置の決定
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        
        // 弾の向きを「狙う位置（高さ含む）」へ向ける
        Quaternion spawnRotation;
        if (spawnPoint != null)
        {
            spawnRotation = spawnPoint.rotation;
        }
        else
        {
            // spawnPointがない場合は発射位置からターゲットへの回転を計算
            Vector3 direction = (targetPosition - spawnPos).normalized;
            spawnRotation = Quaternion.LookRotation(direction);
        }

        // 弾を生成
        Instantiate(bulletPrefab, spawnPos, spawnRotation);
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
