using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 特定のエリアに入ったら別のシーンに移動する処理
/// </summary>
public class AreaMove : MonoBehaviour
{
    /// <summary>
    /// 移動先
    /// </summary>
    [SerializeField] private string BossScene;

    /// <summary>
    /// playerタグを持ったオブジェクトが近づいたら作動
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            SceneManager.LoadScene(BossScene);
        }
    }
}
