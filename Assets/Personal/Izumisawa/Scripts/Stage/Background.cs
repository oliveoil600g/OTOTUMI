using UnityEngine;

public class Background : MonoBehaviour
{
    [Header("1‚¾‚ÆƒJƒƒ‰‚Æ“™‘¬A‚PˆÈ‰º‚¾‚Æ’x‚­‚È‚é")]
    [SerializeField]private float _moveSpeed;

    public void Scroll(Vector2 moveValue)
    {
        transform.Translate(moveValue.x * _moveSpeed, moveValue.y * _moveSpeed, 0f);
    }
}
