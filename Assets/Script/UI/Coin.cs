using UnityEngine;

/// <summary>
/// コインの入手と消去するクラス
/// </summary>
public class Coin : MonoBehaviour
{
    /// <summary>
    /// プレイヤータグを持ったオブジェクトが触れたらコインを取得しコインオブジェクトを消去する処理
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // コイン加算
            CoinManager.Instance.AddCoin(1);

            // コイン消去
            Destroy(gameObject);
        }
    }
}

