using UnityEngine;

/// <summary>
/// 動く足場の処理
/// </summary>
public class TrapFloor : MonoBehaviour
{
    /// <summary>
    /// オブジェクトが移動する距離。
    /// </summary>
    [SerializeField] private float moveDistance = 3f;

    /// <summary>
    /// オブジェクトの移動速度。
    /// </summary>
    [SerializeField] private float speed = 2f;

    /// <summary>
    /// tureの場合(Y)falseの場合
    /// </summary>
    [SerializeField] private bool moveY = false;

    private Vector3 startPos;
    private Rigidbody rb;

    /// <summary>
    /// transformから取得
    /// </summary>
    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Z軸に移動、Y軸に移動の処理を行う。Y軸に移動するかZ軸に移動するかはここで転換する。
    /// </summary>
    void FixedUpdate()
    {
        float move = Mathf.PingPong(Time.time * speed, moveDistance);

        Vector3 nextPos;

        if(moveY)
        {
            nextPos = startPos + new Vector3(0, move, 0);
        }
        else
        {
            nextPos = startPos + new Vector3(0, 0, move);
        }

        rb.MovePosition(nextPos);
    }
}
