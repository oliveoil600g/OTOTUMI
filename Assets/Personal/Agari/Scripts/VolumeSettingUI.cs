using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// 設定画面の音量バー（全体・BGM・SE）を動かしたときに、AudioMixerの音量を変えて保存する
/// </summary>
public class VolumeSettingUI : MonoBehaviour
{
    public const string MASTER_VOLUME_NAME = "MasterVolume";
    public const string BGM_VOLUME_NAME = "BGMVolume";
    public const string SE_VOLUME_NAME = "SEVolume";

    private const float MIN_VOLUME = 0.0001f;
    private const float MAX_VOLUME = 1f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _seSlider;

    private bool _isReady;

    /// <summary>
    /// バーの範囲と保存してある音量を入れて、バーを動かしたときの処理をつなぐ
    /// </summary>
    private void Awake()
    {
        if (_audioMixer == null || _masterSlider == null || _bgmSlider == null || _seSlider == null)
        {
            Debug.LogWarning("VolumeSettingUI: AudioMixer か Slider がインスペクターで空になっている");
            return;
        }

        InitializeSlider(_masterSlider, MASTER_VOLUME_NAME);
        InitializeSlider(_bgmSlider, BGM_VOLUME_NAME);
        InitializeSlider(_seSlider, SE_VOLUME_NAME);

        _masterSlider.onValueChanged.AddListener(ChangeMasterVolume);
        _bgmSlider.onValueChanged.AddListener(ChangeBgmVolume);
        _seSlider.onValueChanged.AddListener(ChangeSeVolume);

        _isReady = true;
    }

    /// <summary>
    /// 保存してある音量をAudioMixerに入れる。AudioMixer.SetFloat は Awake だと効かないので、ここだけ Start でやる
    /// </summary>
    private void Start()
    {
        if (_isReady == false)
        {
            return;
        }

        SetMixerVolume(_audioMixer, MASTER_VOLUME_NAME, _masterSlider.value);
        SetMixerVolume(_audioMixer, BGM_VOLUME_NAME, _bgmSlider.value);
        SetMixerVolume(_audioMixer, SE_VOLUME_NAME, _seSlider.value);
    }

    /// <summary>
    /// 設定画面を閉じたときに、変えた音量をディスクに書き込む
    /// </summary>
    private void OnDisable()
    {
        if (_isReady)
        {
            PlayerPrefs.Save();
        }
    }

    /// <summary>
    /// バーにつないだ処理を外す
    /// </summary>
    private void OnDestroy()
    {
        if (_isReady == false)
        {
            return;
        }

        _masterSlider.onValueChanged.RemoveListener(ChangeMasterVolume);
        _bgmSlider.onValueChanged.RemoveListener(ChangeBgmVolume);
        _seSlider.onValueChanged.RemoveListener(ChangeSeVolume);
    }

    /// <summary>
    /// バーの範囲を決めて、保存してある音量をバーに入れる
    /// </summary>
    private void InitializeSlider(Slider slider, string volumeName)
    {
        slider.wholeNumbers = false;
        slider.minValue = MIN_VOLUME;
        slider.maxValue = MAX_VOLUME;
        slider.SetValueWithoutNotify(GetSavedVolume(volumeName));
    }

    /// <summary>
    /// 全体音量のバーを動かしたとき
    /// </summary>
    private void ChangeMasterVolume(float volume)
    {
        ChangeVolume(MASTER_VOLUME_NAME, volume);
    }

    /// <summary>
    /// BGMのバーを動かしたとき
    /// </summary>
    private void ChangeBgmVolume(float volume)
    {
        ChangeVolume(BGM_VOLUME_NAME, volume);
    }

    /// <summary>
    /// SEのバーを動かしたとき
    /// </summary>
    private void ChangeSeVolume(float volume)
    {
        ChangeVolume(SE_VOLUME_NAME, volume);
    }

    /// <summary>
    /// AudioMixerの音量を変えて、値を覚えておく
    /// </summary>
    private void ChangeVolume(string volumeName, float volume)
    {
        SetMixerVolume(_audioMixer, volumeName, volume);
        PlayerPrefs.SetFloat(volumeName, volume);
    }

    /// <summary>
    /// 保存してある音量を取る。保存がなければ最大にする
    /// </summary>
    public static float GetSavedVolume(string volumeName)
    {
        return PlayerPrefs.GetFloat(volumeName, MAX_VOLUME);
    }

    /// <summary>
    /// 0.0001〜1の音量をデシベル（-80〜0）に直してAudioMixerに入れる
    /// </summary>
    public static void SetMixerVolume(AudioMixer audioMixer, string volumeName, float volume)
    {
        float clampedVolume = Mathf.Clamp(volume, MIN_VOLUME, MAX_VOLUME);
        if (audioMixer.SetFloat(volumeName, Mathf.Log10(clampedVolume) * 20f) == false)
        {
            Debug.LogWarning("AudioMixer に Exposed の " + volumeName + " が見つからない");
        }
    }
}
