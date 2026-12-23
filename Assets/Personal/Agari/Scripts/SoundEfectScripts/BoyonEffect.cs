using System.Collections;
using UnityEngine;

/// <summary>
/// ボヨンッ ジャンプ台にする
/// </summary>
public class BoyonEffect : MonoBehaviour
{
    [SerializeField] private float _effectDuration = 4f;

    [SerializeField] private float _bouncePower = 15f;

    private bool _isBoyon;

    /// <summary>
    /// ジャンプ台にする
    /// </summary>
    public void ApplyBoyonEffect()
    {
        _isBoyon = true;
        StopAllCoroutines();
        StartCoroutine(WaitForEffectEnd());
    }

    /// <summary>
    /// はね上げる
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isBoyon == false)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Player") == false)
        {
            return;
        }

        if (collision.contactCount == 0)
        {
            return;
        }

        //上から乗ると法線は下向き
        if (collision.GetContact(0).normal.y > -0.5f)
        {
            return;
        }

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (playerRb == null)
        {
            return;
        }

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, _bouncePower);
    }

    /// <summary>
    /// 無効で効果を切る
    /// </summary>
    private void OnDisable()
    {
        StopAllCoroutines();
        _isBoyon = false;
    }

    /// <summary>
    /// 時間で戻す
    /// </summary>
    private IEnumerator WaitForEffectEnd()
    {
        yield return PauseManager.WaitForSecondsUnpaused(_effectDuration);
        _isBoyon = false;
    }
}
