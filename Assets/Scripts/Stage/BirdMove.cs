using UnityEngine;

/// <summary>
/// 鳥につけるスクリプト
/// </summary>
public class BirdMove : MonoBehaviour
{
    [SerializeField, Tooltip("鳥の動くスピード")]
    private float _moveSpeed=2f;
    void Update()
    {
        //自動Move
        transform.Translate(new Vector3(-_moveSpeed,0,0)*Time.deltaTime);
    }
}
