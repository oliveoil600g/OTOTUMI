
using UnityEngine;

public class BoarMove : MonoBehaviour
{
    [SerializeField, Tooltip("いのししのスピード")]
    public float moveSpeed = 3f;

    private Rigidbody2D _rb;
    private bool isCharging = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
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
}
