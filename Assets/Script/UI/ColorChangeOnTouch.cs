using Unity.VisualScripting;
using UnityEngine;

public class ColorChangeOnTouch : MonoBehaviour
{
    /// <summary>
    /// オブジェクトの見た目を変更する Renderer コンポーネント。
    /// </summary>
    private Renderer objRenderer;

    /// <summary>
    /// オブジェクトの初期色。
    /// </summary>
    private Color defaultColor;

    /// <summary>
    /// オブジェクトの状態を表す列挙型。
    /// </summary>
    public enum State
    {
        /// <summary>
        /// 通常状態。
        /// </summary>
        DEFAULT,

        /// <summary>
        /// 敵が接触している状態。
        /// </summary>
        ENEMY_TOUCH,

        /// <summary>
        /// プレイヤーが接触している状態。
        /// </summary>
        PLAYER_HOLD,
    };

    /// <summary>
    /// 現在の状態。
    /// </summary>
    private State _state;

    /// <summary>
    /// 敵が接触中かどうか。
    /// </summary>
    private bool _touch_enemy;

    /// <summary>
    /// プレイヤーが接触中かどうか。
    /// </summary>
    private bool _touch_player;

    /// <summary>
    /// 初期化処理。
    /// 状態の設定と Renderer の取得を行う。
    /// </summary>
    private void Start()
    {
        _state = State.DEFAULT;
        _touch_enemy = false;
        _touch_player = false;

        objRenderer = GetComponent<Renderer>();

        if (objRenderer != null)
        {
            defaultColor = objRenderer.material.color;
        }
    }

    /// <summary>
    /// 毎フレーム実行される処理。
    /// 現在の状態に応じてオブジェクトの色を変更する。
    /// </summary>
    private void Update()
    {
        switch (_state)
        {
            case State.DEFAULT:
                objRenderer.material.color = defaultColor;
                break;
            case State.ENEMY_TOUCH:
                objRenderer.material.color = Color.red;
                break;
            case State.PLAYER_HOLD:
                objRenderer.material.color = Color.blue;
                break;
            default:
                objRenderer.material.color = defaultColor;
                break;
        }
    }

    /// <summary>
    /// 他のオブジェクトがトリガーに侵入した際に呼ばれる。
    /// 接触対象に応じて状態を更新する。
    /// </summary>
    /// <param name="other">接触したコライダー。</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            _touch_enemy = true;
        }
        else if (other.CompareTag("Player"))
        {
            _touch_player = true;
        }

        jugdeState();
    }

    /// <summary>
    /// 他のオブジェクトがトリガーから離れた際に呼ばれる。
    /// 接触状態を更新する。
    /// </summary>
    /// <param name="other">離れたコライダー。</param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            _touch_enemy = false;
        }
        else if (other.CompareTag("Player"))
        {
            _touch_player = false;
        }

        jugdeState();
    }

    /// <summary>
    /// 現在の接触状況から状態を判定する。
    /// </summary>
    private void jugdeState()
    {
        if (_touch_enemy)
        {
            _state = State.ENEMY_TOUCH;
        }
        else if (_touch_player)
        {
            _state = State.PLAYER_HOLD;
        }

        if (!_touch_enemy && !_touch_player &&
            _state != State.PLAYER_HOLD)
        {
            _state = State.DEFAULT;
        }
    }

    /// <summary>
    /// オブジェクトが青色状態かどうかを取得する。
    /// </summary>
    /// <returns>
    /// プレイヤー接触状態の場合は true、
    /// それ以外は false。
    /// </returns>
    public bool IsBlue()
    {
        return _state == State.PLAYER_HOLD;
    }
}