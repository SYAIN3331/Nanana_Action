using UnityEngine;

/// <summary>
/// 全ての床が青になったらボスにダメージを与える処理をするクラス
/// </summary>
public class FoorManager : MonoBehaviour
{
    // <summary>
    /// 判定対象となる床オブジェクトの配列。
    /// </summary>
    [SerializeField]
    private ColorChangeOnTouch[] floors;

    /// <summary>
    /// ダメージを与える対象のボス。
    /// </summary>
    [SerializeField]
    private BossMove bossHp;

    /// <summary>
    /// 既にダメージを与えたかどうかを判定するフラグ。
    /// </summary>
    private bool alreadyDamaged = false;

    /// <summary>
    /// すべての床が青色になった場合にボスへダメージを与える。
    /// </summary>
    void Update()
    {
        if(!alreadyDamaged && AreAllFloorsBlue())
        {
            bossHp.TakeDamage(1);
            alreadyDamaged = true;
        }
    }

    /// <summary>
    /// 全ての床が青になったか判断する
    /// </summary>
    /// <returns></returns>
    private bool AreAllFloorsBlue()
    {
        foreach(var floor in floors)
        {
            if (!floor.IsBlue())
                return false;
        }
        return true;
    }

    /// <summary>
    /// ダメージ反映フラグをリセットする
    /// </summary>
    public void ResetJudge()
    {
        alreadyDamaged = false;
    }
}
