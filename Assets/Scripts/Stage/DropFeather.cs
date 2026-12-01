using UnityEngine;

public class DropFeather : MonoBehaviour
{

    [SerializeField, Tooltip("‰H‚ÌPrefab")]
    GameObject feather;

    [SerializeField, Tooltip("‰H‚ğ—‚Æ‚·ŠÔŠu")]
    float dropInterval = 2f;
    [Tooltip("‰Šú‰»‚·‚é—p‚Ì’l")]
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
    /// ‰H‚ğ—‚Æ‚·
    /// </summary>
    public void Drop()
    {
        Instantiate(feather, transform.position, transform.rotation);
    }
}
