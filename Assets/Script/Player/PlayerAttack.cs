using UnityEngine;

/// <summary>
/// プレイヤーの攻撃処理を管理するクラス。
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    /// <summary>
    /// パンチの当たり判定
    /// </summary>
    [SerializeField] private AttackHit punchHit;

    /// <summary>
    /// キックの当たり判定
    /// </summary>
    [SerializeField] private AttackHit kickHit;

    /// <summary>
    /// プレイヤーの体力
    /// </summary>
    private PlayerHeart playerHeart;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    void Start()
    {
        // 同じオブジェクトについている PlayerHealth を取得
        playerHeart = GetComponent<PlayerHeart>();
    }

    /// <summary>
    /// パンチ開始のフレームで呼ばれ、攻撃状態を開始する。
    /// </summary>
    public void OnPunchStart()
    {
        // 攻撃開始（無敵ON扱い）
        if (playerHeart != null)
            playerHeart.StartAttack();

        // 当たり判定ON
        punchHit.ActivateHitbox();
        Debug.Log("start呼ばれた");
    }

    /// <summary>
    /// パンチ終了で呼ばれ、攻撃状態を解除する。
    /// </summary>
    public void OnPunchEnd()
    {
        // 当たり判定OFF
        punchHit.DeactivateHitbox();
        Debug.Log("end呼ばれた");

        // 攻撃終了（無敵OFF扱い）
        if (playerHeart != null)
            playerHeart.EndAttack();
    }

    /// <summary>
    /// キック開始時に呼ばれ、攻撃状態を開始する。
    /// </summary>
    public void OnKickStart()
    {
        kickHit.ActivateHitbox();
        Debug.Log("start呼ばれた");

        if (playerHeart != null)
            playerHeart.StartAttack();
    }

    /// <summary>
    /// キック終了時に呼ばれ、攻撃状態を解除する。
    /// </summary>
    public void OnKickEnd()
    {
        kickHit.DeactivateHitbox();
        Debug.Log("end呼ばれた");

        if (playerHeart != null)
            playerHeart.EndAttack();
    }
}