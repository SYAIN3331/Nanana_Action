using UnityEngine;

/// <summary>
/// 敵オブジェクトを制御するクラス。
/// </summary>
public class Enemybreak : MonoBehaviour
{
    /// <summary>
    /// 敵オブジェクトにアタッチされている Rigidbody コンポーネント。
    /// </summary>
    private Rigidbody rb;

    /// <summary>
    /// 敵が既に起動済みかどうかを判定するフラグ。
    /// </summary>
    private bool isActivated = false;

    /// <summary>
    /// 敵が破壊されたときに出るエフェクトの処理
    /// </summary>
    [SerializeField] private ParticleSystem hitEffect;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    /// <summary>
    /// 敵を起動する。
    /// ヒットエフェクトを再生し、物理演算を有効化して
    /// 一定時間後にオブジェクトを削除する。
    /// </summary>
    public void ActivateEnemy()
    {
        if (isActivated) return;

        if (hitEffect != null)
        {
            ParticleSystem effect =
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            effect.Play(); 

            Destroy(effect.gameObject,2f);
        }

        rb.isKinematic = false;
        isActivated = true;

        Destroy(gameObject, 3f);
    }
}
