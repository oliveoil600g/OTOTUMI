using UnityEngine;
/// <summary>
/// 鳥ににつけるスクリプト
/// </summary>
public class DropFeather : MonoBehaviour
{

    [SerializeField, Tooltip("羽のPrefab")]
    GameObject feather;

    [SerializeField, Tooltip("羽を落とす間隔")]
    float dropInterval = 2f;
    [Tooltip("初期化する用の値")]
    private float _resetDropTime;
    void Start()
    {
        _resetDropTime = dropInterval;
    }

    // Update is called once per frame
    void Update()
    {
        dropInterval -= Time.deltaTime;
        if (dropInterval < 0)
        {
            dropInterval = _resetDropTime;
            Drop();
        }
    }
    /// <summary>
    /// 羽を落とす
    /// </summary>
    public void Drop()
    {
        Instantiate(feather, transform.position, transform.rotation);
    }
}
