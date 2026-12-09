using Unity.VisualScripting;
using UnityEngine;

public class MovableObject : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;

    private Rigidbody2D _rigidbody;

    [SerializeField] private float _mass;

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

        _rigidbody.constraints = RigidbodyConstraints2D.FreezePosition | RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PushObject();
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

    private void PushObject()
    {
        if(_playerController._canpushMass >= _mass)
        {
            _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _rigidbody.linearVelocity = new Vector2(_playerController.GetVelocity().x, 0f);
        }
    }
}
