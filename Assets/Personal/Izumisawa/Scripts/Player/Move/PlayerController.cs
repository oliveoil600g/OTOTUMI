using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// プレイヤーの移動、ジャンプのクラス
/// </summary>
public class PlayerController : MonoBehaviour
{
    public Rigidbody2D _rigidbody;

    [Header("移動速度")]
    [SerializeField] private float _moveSpeed;
    [Header("ダッシュの速度")]
    [SerializeField] private float _dashSpeed;
    private Vector2 _moveValue;

    [Header("ジャンプの最大の高さ")]
    [SerializeField] private float _maxJumpHight;
    [Header("ジャンプの上昇速度")]
    [SerializeField] private float _jumpSpeed;
    private float _nowHight;
    private bool _isJumpReady;
    private bool _isGround = false;

    public float _canpushMass;

    //Awake
    private void Awake()
    {
        if (GetComponent<Rigidbody2D>() == null)
        {
            this.gameObject.AddComponent<Rigidbody2D>();
        }
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _nowHight = 0;
    }

    //FixedUpdate
    private void FixedUpdate()
    {
        //ダッシュ
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            _rigidbody.linearVelocity += new Vector2(_moveValue.x * _dashSpeed * Time.deltaTime, 0f);
        }
        else //移動
        {
            _rigidbody.linearVelocity += new Vector2(_moveValue.x * _moveSpeed * Time.deltaTime, 0f);
        }

        //地面にいるとき
        if (_isGround)
        {
            if (Keyboard.current.spaceKey.isPressed)
            {
                _isJumpReady = true;
                Debug.Log("Jump");
            }
            else
            {
                _isJumpReady = false;
                _nowHight = 0;
            }
        }
        //ジャンプ中
        if (Keyboard.current.spaceKey.isPressed && _nowHight <= _maxJumpHight && _isJumpReady)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpSpeed);
            _nowHight += _jumpSpeed * Time.deltaTime;
        }
        else
        {
            _isJumpReady = false;
            _nowHight = 0;
        }
    }

    /// <summary>
    /// 呼び先にVelocityを渡すメソッド
    /// </summary>
    /// <returns></returns>
    public Vector2 GetVelocity()
    {
        return _rigidbody.linearVelocity;
    }

    /// <summary>
    /// 移動のInputSystem
    /// </summary>
    /// <param name="value"></param>
    void OnMove(InputValue value)
    {
        _moveValue = value.Get<Vector2>();
        Debug.Log("Move");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            _isGround = true;
            _isJumpReady = false;
            Debug.Log("isGround");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            _isGround = false;
            Debug.Log("isNotGround");
        }
    }
}
