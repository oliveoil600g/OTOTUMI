using UnityEngine;

/// <summary>
/// ポーズ中に止める
/// </summary>
public class PauseTarget : MonoBehaviour
{
    [SerializeField] private Behaviour[] _stopBehaviours;

    private Rigidbody2D _rb;

    private bool[] _wasEnabled;

    private Vector2 _savedVelocity;

    private float _savedAngularVelocity;

    private bool _isStopped;

    /// <summary>
    /// 初期設定
    /// </summary>
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_stopBehaviours == null)
        {
            _stopBehaviours = new Behaviour[0];
        }

        _wasEnabled = new bool[_stopBehaviours.Length];
    }

    /// <summary>
    /// 知らせを受け始める
    /// </summary>
    private void OnEnable()
    {
        PauseManager.PauseChanged += OnPauseChanged;
        if (PauseManager.IsPaused)
        {
            Stop();
        }
    }

    /// <summary>
    /// 知らせをやめて戻す
    /// </summary>
    private void OnDisable()
    {
        PauseManager.PauseChanged -= OnPauseChanged;
        Restart();
    }

    /// <summary>
    /// 止めるか戻す
    /// </summary>
    private void OnPauseChanged(bool isPaused)
    {
        if (isPaused)
        {
            Stop();
        }
        else
        {
            Restart();
        }
    }

    /// <summary>
    /// 動きを止める
    /// </summary>
    private void Stop()
    {
        if (_isStopped)
        {
            return;
        }

        _isStopped = true;

        for (int i = 0; i < _stopBehaviours.Length; i++)
        {
            if (_stopBehaviours[i] != null)
            {
                _wasEnabled[i] = _stopBehaviours[i].enabled;
                _stopBehaviours[i].enabled = false;
            }
        }

        if (_rb != null)
        {
            _savedVelocity = _rb.linearVelocity;
            _savedAngularVelocity = _rb.angularVelocity;
            _rb.simulated = false;
        }
    }

    /// <summary>
    /// 止める前に戻す
    /// </summary>
    private void Restart()
    {
        if (_isStopped == false)
        {
            return;
        }

        _isStopped = false;

        for (int i = 0; i < _stopBehaviours.Length; i++)
        {
            if (_stopBehaviours[i] != null)
            {
                _stopBehaviours[i].enabled = _wasEnabled[i];
            }
        }

        if (_rb != null)
        {
            _rb.simulated = true;
            _rb.linearVelocity = _savedVelocity;
            _rb.angularVelocity = _savedAngularVelocity;
        }
    }
}
