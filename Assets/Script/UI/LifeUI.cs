using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// プレイヤーのライフ（ハート）をUI上に表示・更新するクラス。
/// </summary>
public class LifeUI : MonoBehaviour
{
    /// <summary>
    /// ハートアイコンのプレハブ。
    /// </summary>
    [SerializeField] private GameObject hearthPrefab;

    /// <summary>
    /// ハートアイコンを配置する親オブジェクト（例：Horizontal Layout Group）。
    /// </summary>
    [SerializeField] private Transform heartParent;

    /// <summary>
    /// 現在表示中のハートオブジェクトのリスト。
    /// </summary>
    private List<GameObject> hearts = new List<GameObject>();

    /// <summary>
    /// 現在のライフ数に応じてハートを生成・再配置する。
    /// </summary>
    public void UpdateHearts(int currentHealth, int maxHearth)
    {
        foreach (GameObject heart in hearts)
        {
            Destroy(heart);
        }
        hearts.Clear();
        
        for(int i = 0;i < currentHealth; i++)
        {
            GameObject heart = Instantiate(hearthPrefab, heartParent);
            hearts.Add(heart);
        }
    }
}
