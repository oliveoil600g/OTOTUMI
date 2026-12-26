using UnityEngine;

/// <summary>
/// コインを数える
/// </summary>
public class CoinCounter : MonoBehaviour
{
    private int _count;

    /// <summary>
    /// 最初の表示
    /// </summary>
    private void Start()
    {
        ShowCount();
    }

    /// <summary>
    /// 足す
    /// </summary>
    public void AddCoin(int amount)
    {
        _count += amount;
        ShowCount();
    }

    /// <summary>
    /// 表示する
    /// </summary>
    private void ShowCount()
    {
        Debug.Log("コイン: " + _count);
    }
}