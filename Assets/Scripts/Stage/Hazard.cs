
using UnityEngine;

/// <summary>
/// とげにつけるスクリプト
/// </summary>
public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerDeathManager.Instance.Die(other.transform);
            Debug.Log("a");
        }
    }
}
