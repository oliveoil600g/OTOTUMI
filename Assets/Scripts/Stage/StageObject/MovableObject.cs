using UnityEngine;

public class MovableObject : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;

    private Rigidbody2D _rigidbody;

    private void Start()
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
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PushObject();
        }
    }

    private void PushObject()
    {
        _rigidbody.linearVelocity = new Vector2(_playerController.GetVelocity().x,0f);
    }
}
