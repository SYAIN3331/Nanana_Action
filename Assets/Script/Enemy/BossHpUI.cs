using TMPro;
using UnityEngine;

public class BossHpUI : MonoBehaviour
{
    [SerializeField] private BossMove bossHP;

    private TMP_Text hpText;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    void Start()
    {
        hpText = GetComponent<TMP_Text>();
        UpdateHp();
    }

    /// <summary>
    /// 入力処理
    /// </summary>
    void Update()
    {
        UpdateHp();
    }

    /// <summary>
    /// ボスの現在HPと最大HPを取得し、HP表示テキストを更新する。
    /// </summary>
    private void UpdateHp()
    {
        if (bossHP == null) return;

        hpText.text = $"Boss HP : {bossHP.CurrentHP} / {bossHP.MaxHp}"; 
    }

}
