using UnityEngine;

/// <summary>
/// コイン
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private CoinCounter _coinCounter;

    private bool _isCollected;

    /// <summary>
    /// 触れたら足して消える
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isCollected)
        {
            return;
        }

        if (other.CompareTag("Player") == false)
        {
            return;
        }

        _isCollected = true;

        if (_coinCounter != null)
        {
            _coinCounter.AddCoin(1);
        }
        else
        {
            Debug.LogWarning("Coin の Coin Counter が設定されていません: " + gameObject.name);
        }

        Destroy(gameObject);
    }
}