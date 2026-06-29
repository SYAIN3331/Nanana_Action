using UnityEngine;

/// <summary>
/// プレイヤーの攻撃が敵に当たった際の動作を管理するクラス
/// </summary>
public class AttackHit : MonoBehaviour
{
    /// <summary>
    /// 吹き飛ばす力
    /// </summary>
    public float knockbackForce = 10f;

    /// <summary>
    /// 当たる対象のタグ
    /// </summary>
    public string targetTag = "Enemy";

    /// <summary>
    /// 攻撃判定が有効かどうか
    /// </summary>
    private bool isActive = false;

    /// <summary>
    /// 攻撃が当たったかどうか
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        // 何に当たったか表示
        Debug.Log($"{gameObject.name} が {other.gameObject.name} に接触");

        if (other.CompareTag(targetTag))
        {
            Debug.Log($"攻撃命中！ 相手: {other.gameObject.name}");

            Enemybreak enemyBreak = other.GetComponent<Enemybreak>();
            if (enemyBreak != null)
            {
                enemyBreak.ActivateEnemy();
            }

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 knockbackDir = transform.forward + Vector3.up * 0.2f;
                rb.AddForce(knockbackDir.normalized * knockbackForce, ForceMode.Impulse);
            }
        }
    }

    /// <summary>
    /// 攻撃開始時に呼ぶ
    /// </summary>
    public void ActivateHitbox()
    {
        isActive = true;
    }

    /// <summary>
    /// 攻撃終了時に呼ぶ
    /// </summary>
    public void DeactivateHitbox()
    {
        isActive = false;
    }
}
