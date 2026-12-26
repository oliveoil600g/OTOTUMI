
using UnityEngine;

/// <summary>
/// GameManagerにつけるスクリプト
/// </summary>
public class FallDeath : MonoBehaviour
{
    [SerializeField] private float deathY = -10f;
    [SerializeField] Transform player;

    private bool hasFallen;

    void Update()
    {
        if (player.position.y <= deathY && !hasFallen)
        {
            hasFallen = true;

            // プレイヤーを復活させる
            PlayerDeathManager.Instance.Die(player);
            FadeSystem.Instance.Fade();

            Debug.Log("PlayerDeath");
        }

        // 復活して死亡判定より上に行ったら再判定可能にする
        if (player.position.y > deathY)
        {
            hasFallen = false;
        }
    }
}
