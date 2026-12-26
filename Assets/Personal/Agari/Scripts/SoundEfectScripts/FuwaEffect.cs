using System.Collections;
using UnityEngine;

/// <summary>
/// ふわっ 軽くする
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class FuwaEffect : SoundEffect
{
    [SerializeField] private float _pushMass = 0.1f;

    [SerializeField] private float _effectDuration = 4f;

    [SerializeField] private float _slowGravityScale = 0.3f;
    
    [SerializeField] private float _lightMass = 0.1f;
    
    private Rigidbody2D _rb;
    
    private float _defaultMass;
    
    private float _defaultGravityScale;
    
    /// <summary>
    /// 元の値を覚える
    /// </summary>
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _defaultMass = _rb.mass;
        _defaultGravityScale = _rb.gravityScale;
    }

    private void Start()
    {
        ApplyFuwaEffect();
    }

    /// <summary>
    /// 軽くする
    /// </summary>
    public void ApplyFuwaEffect()
    {
        gameObject.GetComponent<MovableObject>().SetMass(_pushMass);
        _rb.mass = _lightMass;
        _rb.gravityScale = _slowGravityScale;
        StopAllCoroutines();
        StartCoroutine(WaitForEffectEnd());
    }

    /// <summary>
    /// 無効で戻す
    /// </summary>
    private void OnDisable()
    {
        StopAllCoroutines();
        ResetWeight();
    }

    /// <summary>
    /// 時間で戻す
    /// </summary>
    private IEnumerator WaitForEffectEnd()
    {
        yield return PauseManager.WaitForSecondsUnpaused(_effectDuration);
        ResetWeight();
    }

    /// <summary>
    /// 重さと重力を戻す
    /// </summary>
    private void ResetWeight()
    {
        if (_rb == null)
        {
            return;
        }

        _rb.mass = _defaultMass;
        _rb.gravityScale = _defaultGravityScale;
    }
}
