using UnityEngine;

/// <summary>
/// チェックポイントのゲームオブジェクトにつくるスクリプト
/// </summary>
public class CheckPoint : MonoBehaviour
{
    [SerializeField] CheckPointManager checkPointManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            checkPointManager.SetCheckPointPosition(other.transform);
            Debug.Log("SetCheckPoint");
        }
    }
}