using UnityEngine;

/// <summary>
/// ぐーぐー 眠らせる
/// </summary>
public class GuuguuEffect : MonoBehaviour
{
    [SerializeField] private GameObject _guuEffectPrefab;

    private Rigidbody2D _rb;

    private BoarMove _boarMove;

    private bool _isSleeping;

    /// <summary>
    /// 初期設定
    /// </summary>
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _boarMove = GetComponent<BoarMove>();
    }

    /// <summary>
    /// 眠らせる
    /// </summary>
    public void ApplyGuuguuEffect()
    {
        if (PauseManager.IsPaused)
        {
            return;
        }

        if (_isSleeping)
        {
            return;
        }

        _isSleeping = true;

        if (_boarMove != null)
        {
            _boarMove.enabled = false;
        }

        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
        }

        if (_guuEffectPrefab != null)
        {
            Instantiate(_guuEffectPrefab, transform.position, Quaternion.identity);
        }
    }

    /// <summary>
    /// 起こす
    /// </summary>
    public void WakeUp()
    {
        if (PauseManager.IsPaused)
        {
            return;
        }

        if (_isSleeping == false)
        {
            return;
        }

        _isSleeping = false;

        if (_boarMove != null)
        {
            _boarMove.enabled = true;
        }
    }

    /// <summary>
    /// 音を外されたら起こす
    /// </summary>
    public void RemoveGuuguuEffect()
    {
        WakeUp();
    }
}