using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// ゲームオーバーを管理するクラス
/// </summary>
public class GameOverContlroller : MonoBehaviour
{
    /// <summary>
    /// ゲームオーバーテキスト
    /// </summary>
    [SerializeField] private TextMeshProUGUI gameOverText;

    /// <summary>
    /// タイトルへ戻るまでの時間
    /// </summary>
    [SerializeField] private float returnDelay = 3f;

    /// <summary>
    /// タイトルシーン名
    /// </summary>
    [SerializeField] private string titleSceneName = "Title Scene";

    /// <summary>
    /// ゲームオーバー判定
    /// </summary>
    private bool isGameOver = false;

    private void Start()
    {
        // 最初は非表示
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("StopCamera") && !isGameOver)
        {
            GameOver();
        }
    }

    /// <summary>
    /// テキスト表示
    /// </summary>
    private void GameOver()
    {
        Debug.Log("GameOver呼ばれた");

        isGameOver = true;

        if (gameOverText != null)
        {
            Debug.Log("Text表示処理");

            gameOverText.gameObject.SetActive(true);
        }

        Invoke(nameof(ReturnToTitle), returnDelay);
    }

    /// <summary>
    /// タイトルへ戻る
    /// </summary>
    private void ReturnToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
