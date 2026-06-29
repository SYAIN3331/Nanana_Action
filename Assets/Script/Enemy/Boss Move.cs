using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ボスキャラクターのHP管理、ダメージ処理、死亡演出等を管理するクラス
/// </summary>
public class BossMove : MonoBehaviour
{
    /// <summary>
    /// ボスの最大HP。
    /// </summary>
    [Header("HP")]
    [SerializeField] private int maxHp = 3;

    /// <summary>
    /// 死亡後にオブジェクトを削除するまでの待機時間。
    /// </summary>
    [Header("Death")]
    private float deathDelay = 2.0f;

    /// <summary>
    /// 勝利UI関連の設定。
    /// </summary>
    [Header("Win Ui")]

    /// <summary>
    /// ボス撃破時に表示する勝利UI。
    /// </summary>
    [SerializeField] private GameObject winUi;

    /// <summary>
    /// タイトル画面へ戻るまでの待機時間。
    /// </summary>
    [SerializeField] private float returnDelay = 3.0f;

    /// <summary>
    /// 遷移先となるタイトルシーン名。
    /// </summary>
    [SerializeField] private string titleSceneName = "Title Scene";

    /// <summary>
    /// カメラ演出関連の設定。
    /// </summary>
    [Header("Camera")]

    /// <summary>
    /// ボス撃破演出時にカメラが移動する目標地点。
    /// </summary>
    [SerializeField] private Transform bossCameraPoint;

    /// <summary>
    /// メインカメラ。
    /// </summary>
    [SerializeField] private Camera mainCamera;

    /// <summary>
    /// 通常時のカメラ追従スクリプト。
    /// </summary>
    [SerializeField] private MonoBehaviour followCamera;

    /// <summary>
    /// プレイヤーHP表示用スクリプト。
    /// </summary>
    [SerializeField] private MonoBehaviour HpPlayer;

    /// <summary>
    /// ボスHP表示用スクリプト。
    /// </summary>
    [SerializeField] private MonoBehaviour HpBoss;

    /// <summary>
    /// カメラの初期位置。
    /// </summary>
    private Vector3 originalCamPos;

    /// <summary>
    /// カメラの初期回転。
    /// </summary>
    private Quaternion originalCamRot;

    /// <summary>
    /// 現在のHP。
    /// </summary>
    private int currentHp;

    /// <summary>
    /// ボスが死亡済みかどうかを判定するフラグ。
    /// </summary>
    private bool isDead = false;

    /// <summary>
    /// ボスのアニメーター。
    /// </summary>
    private Animator animator;

    /// <summary>
    /// 現在のHPを取得する。
    /// </summary>
    public int CurrentHP => currentHp;

    /// <summary>
    /// 最大HPを取得する。
    /// </summary>
    public int MaxHp => maxHp;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    void Start()
    {
        currentHp = maxHp;
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// ボスにダメージを与える処理
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHp -= damage;
        Debug.Log("Boss Hp" + currentHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// ボスの死亡処理とアニメーションを再生
    /// </summary>
    private void Die()
    {
        isDead = true;

        if (animator != null)
        {
            animator.SetTrigger("Death");
            Time.timeScale = 1.0f;
        }

        StartCoroutine(DeathSequence());
    }

    /// <summary>
    /// ボス撃破時の演出シーケンスを実行する。
    /// カメラ演出、スローモーション、UI表示、
    /// タイトル画面への遷移を行う。
    /// </summary>
    /// <returns></returns>
    private IEnumerator DeathSequence()
    {
        followCamera.enabled = false;
        HpPlayer.enabled = false;
        HpPlayer.gameObject.SetActive(false);
        HpBoss.enabled = false;

        Debug.Log("ズームアップ");
        originalCamPos = mainCamera.transform.position;
        originalCamRot = mainCamera.transform.rotation;

        Time.timeScale = 0.3f;
        Time.fixedDeltaTime = 0.07f * Time.timeScale;

        yield return StartCoroutine(MoveCameraToPoint(bossCameraPoint, 0.4f));
        
        // 演出の余韻（リアルタイム）
        yield return new WaitForSecondsRealtime(3.0f);

        // 時間を元に戻す
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;

        // 少し待ってから次の処理（リザルト表示など）
        yield return new WaitForSecondsRealtime(3.0f);
        if (winUi != null)
        {
            winUi.SetActive(true);
        }
        yield return new WaitForSecondsRealtime(1.0f);
        SceneManager.LoadScene(titleSceneName);
        //Destroy(gameObject);
    }

    /// <summary>
    /// カメラを指定した位置と回転へ滑らかに移動させる。
    /// </summary>
    /// <param name="target"></param>
    /// <param name="duration"></param>
    /// <returns></returns>
    private IEnumerator MoveCameraToPoint(Transform target, float duration)
    {
        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;

            mainCamera.transform.position =
                Vector3.Lerp(startPos, target.position, t);

            mainCamera.transform.rotation =
                Quaternion.Slerp(startRot, target.rotation, t);

            yield return null;
        }

        mainCamera.transform.SetPositionAndRotation(
            target.position,
            target.rotation
        );
    }

}
