
using UnityEngine;
/// <summary>
/// GameManagerにつけるスクリプト
/// </summary>
public class PlayerDeathManager : MonoBehaviour
{
    public static PlayerDeathManager Instance { get; private set; }

    private CheckPointManager checkPointManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // CheckPointManagerからチェックポイントを取得
        checkPointManager = FindFirstObjectByType<CheckPointManager>();

        if (checkPointManager == null)
        {
            Debug.LogError("CheckPointManagerが見つかりません");
        }
    }
    /// <summary>
    /// プレイヤーをリスポーン地点に戻す
    /// </summary>
    public void Die(Transform player)
    {
        //Dieの呼び出し方法は PlayerDeathManager.Instance.Die(プレイヤーのTransform);

        if (player == null || checkPointManager == null)
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // 速度をリセット
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // チェックポイントに戻す
        player.position = checkPointManager.checkPoint;
        player.rotation = Quaternion.identity;
    }
}
