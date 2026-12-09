using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// プレイヤーのしゃがませるクラス
/// </summary>
public class PlayerCrouch : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider2D;
    private Sprite _defaultSprite;
    [Header("しゃがんだ時の画像")]
    [SerializeField] private Sprite _crouchSprite;
    private Vector2 _defaultSize;
    [Header("しゃがんだ時の当たり判定の大きさ")]
    [SerializeField] private Vector2 _crouchSize;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider2D = GetComponent<BoxCollider2D>();

        _defaultSprite = _spriteRenderer.sprite;
        _defaultSize = _boxCollider2D.size;
    }

    private void Update()
    {
        if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.sKey.isPressed)
        {
            _spriteRenderer.sprite = _crouchSprite;
            _boxCollider2D.size = _crouchSize;
        }
        else
        {
            _spriteRenderer.sprite = _defaultSprite;
            _boxCollider2D.size = _defaultSize;
        }
    }
}
