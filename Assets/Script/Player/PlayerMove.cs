using UnityEngine;

/// <summary>
/// プレイヤーの移動、ジャンプなどの基本動作を管理するクラス
/// </summary>
public class PlayerMove : MonoBehaviour
{
    /// <summary>
    /// プレイヤーの移動速度
    /// </summary>
    [SerializeField] private float speed = 5f;

    /// <summary>
    /// 回転速度
    /// </summary>
    [SerializeField] private float rotationSpeed = 10f;

    /// <summary>
    /// ジャンプ力
    /// </summary>
    [SerializeField] private float jumpForce = 5f;

    /// <summary>
    /// コンボの持続時間
    /// </summary>
    [SerializeField] private float comboTime = 1f;

    /// <summary>
    /// Rigidbody
    /// </summary>
    private Rigidbody rb;

    /// <summary>
    /// Animator
    /// </summary>
    private Animator animator;

    /// <summary>
    /// 地面に接しているか
    /// </summary>
    private bool isGrounded = true;

    /// <summary>
    /// 操作可能か
    /// </summary>
    private bool isControllable = true;

    /// <summary>
    /// パンチした時間
    /// </summary>
    private float lastPunchTime;

    /// <summary>
    /// パンチ済みか
    /// </summary>
    private bool punched;

    /// <summary>
    /// 移動とジャンプを停止する
    /// </summary>
    private bool canMove = true;

    /// <summary>
    /// 入力方向
    /// </summary>
    private Vector3 moveInput;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        rb.freezeRotation = true;
    }

    /// <summary>
    /// 入力処理
    /// </summary>
    void Update()
    {
        if (!isControllable)
        {
            moveInput = Vector3.zero;
            return;
        }

        // 攻撃中は移動とジャンプを禁止
        if (canMove)
        {
            MoveInput();
            JumpInput();
        }
        else
        {
            moveInput = Vector3.zero;
        }

        // 攻撃入力は常に受け付ける
        AttackInput();

        UpdateAnimation();
    }

    /// <summary>
    /// 物理移動
    /// </summary>
    void FixedUpdate()
    {
        if (!isControllable) return;

        Move();
    }

    /// <summary>
    /// 移動入力取得
    /// </summary>
    void MoveInput()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Transform cam = Camera.main.transform;

        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0f;
        camRight.y = 0f;

        moveInput =
            (camForward.normalized * v +
             camRight.normalized * h).normalized;
    }

    /// <summary>
    /// 移動処理
    /// </summary>
    void Move()
    {
        // 移動
        Vector3 move =
            moveInput * speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + move);

        // 向き変更
        if (moveInput.magnitude > 0.1f)
        {
            Quaternion targetRot =
                Quaternion.LookRotation(moveInput);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }

    /// <summary>
    /// ジャンプ入力
    /// </summary>
    void JumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    /// <summary>
    /// ジャンプ
    /// </summary>
    void Jump()
    {
        rb.AddForce(
            Vector3.up * jumpForce,
            ForceMode.Impulse
        );

        isGrounded = false;

        animator.SetBool("isJump", true);
    }

    /// <summary>
    /// 攻撃入力
    /// </summary>
    void AttackInput()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // 1発目のパンチ
            if (!punched)
            {
                animator.SetTrigger("attack");

                punched = true;
                lastPunchTime = Time.time;

                canMove = false;
            }
            // コンボ受付時間内ならキック
            else if (Time.time - lastPunchTime <= comboTime)
            {
                animator.SetTrigger("kick");

                punched = false;

                canMove = false;
            }
        }

        // コンボ受付終了
        if (punched &&
            Time.time - lastPunchTime > comboTime)
        {
            punched = false;
        }
    }

    /// <summary>
    /// アニメーション更新
    /// </summary>
    void UpdateAnimation()
    {
        bool isRunning = moveInput.magnitude > 0.1f;

        animator.SetBool("isRunning", isRunning);
    }

    /// <summary>
    /// 接地判定
    /// </summary>
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Enemy"))
        {
            isGrounded = true;

            animator.SetBool("isJump", false);
        }
    }

    /// <summary>
    /// 固定を解除し移動できるようにする
    /// </summary>
    public void AttackEnd()
    {
        canMove = true;
    }

    /// <summary>
    /// ゲームオーバー時
    /// </summary>
    public void DisableControl()
    {
        isControllable = false;

        moveInput = Vector3.zero;

        animator.SetBool("isRunning", false);
        animator.SetBool("isJump", false);
    }
}

