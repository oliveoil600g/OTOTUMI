
using UnityEngine;

/// <summary>
/// いのししにつけるスクリプト
/// </summary>
public class BoarMove : MonoBehaviour
{
    [SerializeField, Tooltip("いのししのスピード")]
    public float moveSpeed = 3f;

    private CheckPointManager checkPointManager;

    private Rigidbody2D _rb;
    private bool isCharging = false;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        //突進
        if (isCharging)
        {
            _rb.MovePosition(
                _rb.position + Vector2.left * moveSpeed * Time.fixedDeltaTime
            );
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isCharging = true;
            Debug.Log("突進開始！");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isCharging = false;
            Debug.Log("突進停止！");
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerDeathManager.Instance.Die(collision.transform);
        }
    }
}
