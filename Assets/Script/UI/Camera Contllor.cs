using UnityEngine;

/// <summary>
/// カメラを制御するクラス
/// </summary>
public class CameraContllor : MonoBehaviour
{
    /// <summary>
    /// 追従対象となるプレイヤーのTransform。
    /// </summary>
    public Transform player;

    /// <summary>
    /// カメラとプレイヤーとの位置関係（オフセット）。
    /// </summary>
    public Vector3 offset;

    /// <summary>
    /// カメラがプレイヤーを追従するかどうか。
    /// </summary>
    private bool isFollowing = true;

    /// <summary>
    /// 初期化処理。開始時にカメラとプレイヤーとの相対位置（オフセット）を計算する。
    /// </summary>
    void Start()
    {
        offset = transform.position - player.position;
    }

    /// <summary>
    /// プレイヤーの位置に合わせてカメラを移動させる。
    /// </summary>
    void Update()
    {
        if (isFollowing)
        {
            transform.position = player.position + offset;
        }
    }

    /// <summary>
    /// カメラの追従を停止する。
    /// </summary>
    public void StopFollow()
    {
        isFollowing = false;
    }
}
