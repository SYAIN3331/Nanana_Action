using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>、
/// ゲームクリア演出を表示し、指定時間後にシーンを切り替えるクラス。
/// </summary>
public class GameClearErea : MonoBehaviour
{
    /// <summary>
    /// クリア後に遷移するシーン名。
    /// 例：「Title Scene」など。
    /// </summary>
    public string clearSceneName = "Title Scene";

    /// <summary>
    /// ゲームクリア表示後にシーンを切り替えるまでの待機時間（秒）。
    /// </summary>
    public float delayTime = 2f;

    /// <summary>
    /// ゲームクリア時に表示するUIテキスト（例：GameClear!）。
    /// </summary>
    public GameObject gameClearText;

    /// <summary>
    /// 初期化処理。開始時にゲームクリアテキストを非表示にする。
    /// </summary>
    private void Start()
    {
        if(gameClearText != null)
        {
            gameClearText.SetActive(false);
        }
    }

    /// <summary>
    /// トリガーにプレイヤーが侵入した際の処理。
    /// プレイヤーが触れた場合、ゲームクリア演出を開始する。
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("ゲームクリア");
            StartCoroutine(ClearGame());
        }
    }

    /// <summary>
    /// ゲームクリア演出を行い、一定時間後に指定シーンへ遷移するコルーチン。
    /// </summary>
    private System.Collections.IEnumerator ClearGame()
    {
        if(gameClearText != null)
        {
            gameClearText.SetActive(true);
        }

        yield return new WaitForSeconds(delayTime);

        SceneManager.LoadScene(clearSceneName);
    }
}
