using UnityEngine;


/// <summary>
/// プレイヤーが押せるオブジェクトにするクラス
/// </summary>
public class MovableObject : MonoBehaviour
{
    [Header("プレイヤーの移動スクリプト")]
    [SerializeField] private PlayerController _playerController;

    private Rigidbody2D _rigidbody;

    [Header("オブジェクトの重さ")]
    [SerializeField] private float _mass;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        if (_rigidbody == null)
        {
            gameObject.AddComponent<Rigidbody2D>();
            _rigidbody = GetComponent<Rigidbody2D>();
        }
        if (_playerController == null)
        {
            _playerController = FindAnyObjectByType<PlayerController>();
        }

        _rigidbody.constraints = RigidbodyConstraints2D.FreezePosition | RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PushObject(collision.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _rigidbody.linearVelocity = new Vector2(0f,0f);
            _rigidbody.constraints = RigidbodyConstraints2D.FreezePosition | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    /// <summary>
    /// オブジェクトを押すメソッド
    /// </summary>
    private void PushObject(Transform player)
    {
        if(_playerController._canpushMass >= _mass)
        {
            var playerVel = new Vector2(_playerController.GetVelocity().x, 0f);
            if (playerVel.x <= 0 && player.position.x - transform.position.x >= 0 ||
                playerVel.x >= 0 && player.position.x - transform.position.x <= 0)
            {
                _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
                _rigidbody.linearVelocity = playerVel;
            }
        }
    }

    public void SetMass(float mass)
    {
        _mass = mass;
    }
}
