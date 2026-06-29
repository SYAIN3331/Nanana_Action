using TMPro;
using UnityEngine;

/// <summary>
/// コインの所持数をUIへ反映するクラス。
/// </summary>
public class CoinManager : MonoBehaviour
{
    /// <summary>
    /// CoinManager のインスタンス。
    /// </summary>
    public static CoinManager Instance;

    /// <summary>
    /// 現在のコインの所持数
    /// </summary>
    private int coinCount = 0;

    /// <summary>
    /// コインのUIテキストを表示
    /// </summary>
    [SerializeField] private TextMeshProUGUI coinText;

    /// <summary>
    /// シングルトンインスタンスを設定する
    /// </summary>
    private void Awake()
    {
        // シングルトン化（どこからでも呼べるように）
        if (Instance == null) Instance = this;
    }

    /// <summary>
    /// UIに集めたコインを加算する
    /// </summary>
    /// <param name="amount"></param>
    public void AddCoin(int amount = 1)
    {
        coinCount += amount;
        UpdateUI();
    }

    /// <summary>
    /// コイン数表示UIを更新する。
    /// </summary>
    private void UpdateUI()
    {
        coinText.text = "Coins : " + coinCount;
    }
}
