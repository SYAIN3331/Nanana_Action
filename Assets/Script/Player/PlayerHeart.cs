using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// プレイヤーの体力を管理するクラス
/// </summary>
public class PlayerHeart : MonoBehaviour
{
    /// <summary>
    /// プレイヤーの最大ライフ。
    /// </summary>
    [SerializeField] private int maxHealth = 3;

    /// <summary>
    /// 現在のライフ。
    /// </summary>
    private int currentHealth;

    /// <summary>
    /// プレイヤーのアニメーター。
    /// </summary>
    private Animator animator;

    /// <summary>
    /// 無敵状態かどうか。
    /// </summary>
    private bool isInvincible = false;

    /// <summary>
    /// 攻撃中かどうか。
    /// </summary>
    private bool isAttacking = false;

    /// <summary>
    /// 無敵状態の持続時間（秒）。
    /// </summary>
    [SerializeField] private float invincibleTime = 1.0f;

    /// <summary>
    /// プレイヤーの移動スクリプト。
    /// </summary>
    private PlayerMove playerMove;

    /// <summary>
    /// プレイヤーの攻撃スクリプト。
    /// </summary>
    private PlayerAttack playerAttack;

    /// <summary>
    /// ゲームオーバー用のUI。
    /// </summary>
    [SerializeField] private GameObject gameOverUI;

    /// <summary>
    /// ライフUIを管理するクラス。
    /// </summary>
    [SerializeField] private LifeUI lifeUI;

    /// <summary>
    /// 初期化処理。ライフ値やUIの初期設定を行う。
    /// </summary>
    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false); // 最初は非表示
        }

        if (lifeUI != null)
            lifeUI.UpdateHearts(currentHealth, maxHealth);
    }

    /// <summary>
    /// 敵との衝突時にダメージを受ける処理。
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    /// <summary>
    /// トリガー衝突時にダメージを受ける処理。
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.layer == LayerMask.NameToLayer("PlayerBody"))
        {
            if (other.CompareTag("Enemy"))
            {
                TakeDamage();
            }
        }
    }

    /// <summary>
    /// ダメージを受けた際の処理を行う。
    /// </summary>
    void TakeDamage()
    {
        if (isInvincible || isAttacking) return;

        currentHealth--;
        Debug.Log("ライフ: " + currentHealth);

        if (animator != null)
        {
            animator.SetTrigger("Damage");
        }

        if(lifeUI != null)
        {
            lifeUI.UpdateHearts(currentHealth, maxHealth);
        }

        if(currentHealth <= 0)
        {
            StartCoroutine(PlayDownAndGameOver());
        }
        else
        {
            StartCoroutine(ActivateInvincibility());
        }
    }

    /// <summary>
    /// ゲームオーバーの処理
    /// </summary>
    public void GameOver()
    {
        Debug.Log("ゲームオーバー");
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
        StartCoroutine(GoToTitleScene());

        StartCoroutine(GoToTitleScene());
    }

    /// <summary>
    /// 一定時間待機後にタイトルシーンへ戻る。
    /// </summary>
    System.Collections.IEnumerator GoToTitleScene()
    {
        yield return new WaitForSeconds(2f); 
        SceneManager.LoadScene("Title Scene"); 
    }

    /// <summary>
    /// 一定時間の無敵状態を有効にするコルーチン。
    /// </summary>
    System.Collections.IEnumerator ActivateInvincibility()
    {
        isInvincible = true;
        Debug.Log("無敵状態開始");
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
        Debug.Log("無敵状態終了");
    }

    /// <summary>
    /// ゲームオーバー処理を行うコルーチン。
    /// </summary>
    System.Collections.IEnumerator PlayDownAndGameOver()
    {
        if (animator != null)
        {
            animator.SetTrigger("Down");
        }

        var move = GetComponent<PlayerMove>();
        if (move != null)
            move.DisableControl();

        var attack = GetComponent<PlayerAttack>();
        if (attack != null)
            attack.enabled = false;

        yield return new WaitForSeconds(2.0f);

        GameOver();
    }

    /// <summary>
    /// 攻撃開始時に呼び出し、攻撃中フラグを有効化する。
    /// </summary>
    public void StartAttack()
    {
        isAttacking = true;
    }

    /// <summary>
    /// 攻撃終了時に呼び出し、攻撃中フラグを解除する。
    /// </summary>
    public void EndAttack()
    {
        isAttacking = false;
    }
}

