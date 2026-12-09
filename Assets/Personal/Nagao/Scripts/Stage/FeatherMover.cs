using UnityEngine;

public class FeatherMover : MonoBehaviour
{
    [Header("İ’è")]
    [SerializeField,Tooltip("d—Í")]
    public  float gravityScale = 0.2f;

    [SerializeField, Tooltip("‰Hª‚ªÁ‚¦‚é‚Ü‚Å‚ÌŠÔ")]
    public float _destroyTime=2;

    private Rigidbody _rb;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Destroy(gameObject, _destroyTime);
    }
    void FixedUpdate()
    {
        // İ’è‚µ‚½”{—¦‚É‡‚í‚¹‚Äd—Í‚ğŒy‚­‚µ‚Ä‰Á‚¦‚é
        _rb.AddForce(Physics.gravity * (gravityScale - 1.0f), ForceMode.Acceleration);
    }
}