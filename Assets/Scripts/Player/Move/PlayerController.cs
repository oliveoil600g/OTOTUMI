using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rigidbody;

    [SerializeField] private float _moveSpeed;
    private Vector2 _moveValue;

    [SerializeField] private int _maxJumpHight;
    [SerializeField] private float _jumpSpeed;
    private float _nowHight;
    private bool _isJumpReady;
    private bool _isGround = false;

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
        _rigidbody.linearVelocity += new Vector2(_moveValue.x * _moveSpeed * Time.deltaTime, 0f);

        //’n–Ê‚É‚¢‚é‚Æ‚«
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
        //ƒWƒƒƒ“ƒv’†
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
    /// ˆÚ“®‚ÌInputSystem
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
