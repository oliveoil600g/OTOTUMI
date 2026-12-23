using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

/// <summary>
/// ポーズ画面を出す
/// </summary>
public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject _pauseRoot;

    [SerializeField] private GameObject _pauseMenu;

    [SerializeField] private GameObject _settingsMenu;

    [SerializeField] private Volume _blurVolume;

    /// <summary>
    /// ポーズ中かどうか
    /// </summary>
    public static bool IsPaused { get; private set; }

    /// <summary>
    /// ポーズの開け閉め
    /// </summary>
    public static event Action<bool> PauseChanged;

    /// <summary>
    /// ポーズ中は進まない待ち
    /// </summary>
    public static IEnumerator WaitForSecondsUnpaused(float seconds)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            if (IsPaused == false)
            {
                elapsed += Time.deltaTime;
            }
            yield return null;
        }
    }

    /// <summary>
    /// 最初は閉じる
    /// </summary>
    private void Awake()
    {
        Close();
    }

    /// <summary>
    /// Escで開け閉め
    /// </summary>
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame == false)
        {
            return;
        }

        if (IsPaused == false)
        {
            Pause();
            return;
        }

        if (_settingsMenu != null && _settingsMenu.activeSelf)
        {
            CloseSettings();
            return;
        }

        Resume();
    }

    /// <summary>
    /// 破棄時にポーズを解く
    /// </summary>
    private void OnDestroy()
    {
        if (IsPaused)
        {
            SetPaused(false);
        }
    }

    /// <summary>
    /// ポーズ開始
    /// </summary>
    public void Pause()
    {
        if (IsPaused)
        {
            return;
        }

        SetPaused(true);
        _pauseRoot.SetActive(true);
        _pauseMenu.SetActive(true);
        _settingsMenu.SetActive(false);
        SetBlur(1f);
    }

    /// <summary>
    /// ポーズ終了
    /// </summary>
    public void Resume()
    {
        if (IsPaused == false)
        {
            return;
        }

        SetPaused(false);
        Close();
    }

    /// <summary>
    /// 設定を開く
    /// </summary>
    public void OpenSettings()
    {
        _pauseMenu.SetActive(false);
        _settingsMenu.SetActive(true);
    }

    /// <summary>
    /// 設定を閉じる
    /// </summary>
    public void CloseSettings()
    {
        _settingsMenu.SetActive(false);
        _pauseMenu.SetActive(true);
    }

    /// <summary>
    /// 図鑑を開く 未実装
    /// </summary>
    public void OpenZukan()
    {
    }

    /// <summary>
    /// ステージを出る 未実装
    /// </summary>
    public void ExitStage()
    {
    }

    /// <summary>
    /// 状態を変えて知らせる
    /// </summary>
    private void SetPaused(bool isPaused)
    {
        IsPaused = isPaused;
        if (PauseChanged != null)
        {
            PauseChanged(isPaused);
        }
    }

    /// <summary>
    /// 画面を閉じる
    /// </summary>
    private void Close()
    {
        _pauseRoot.SetActive(false);
        SetBlur(0f);
    }

    /// <summary>
    /// ぼかしを変える
    /// </summary>
    private void SetBlur(float weight)
    {
        if (_blurVolume != null)
        {
            _blurVolume.weight = weight;
        }
    }
}
