using UnityEngine;

/// <summary>
/// 鳥の羽Prefabにつけるスクリプト
/// </summary>
public class FeatherMover : MonoBehaviour
{
    [Header("設定")]
    [SerializeField,Tooltip("重力")]
    public  float gravityScale = 0.2f;

    [SerializeField, Tooltip("羽根が消えるまでの時間")]
    public float _destroyTime=2;

    private Rigidbody _rb;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Destroy(gameObject, _destroyTime);
    }
    void FixedUpdate()
    {
        // 設定した倍率に合わせて重力を軽くして加える
        _rb.AddForce(Physics.gravity * (gravityScale - 1.0f), ForceMode.Acceleration);
    }
}