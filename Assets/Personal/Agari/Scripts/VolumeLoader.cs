using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// シーンが始まったときに、保存してある音量をAudioMixerに入れる（設定画面を開く前から効かせる）
/// </summary>
public class VolumeLoader : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;

    /// <summary>
    /// 全体・BGM・SEの音量をAudioMixerに入れる。AudioMixer.SetFloat は Awake だと効かないので Start でやる
    /// </summary>
    private void Start()
    {
        if (_audioMixer == null)
        {
            Debug.LogWarning("VolumeLoader: AudioMixer がインスペクターで空になっている");
            return;
        }

        SetSavedVolume(VolumeSettingUI.MASTER_VOLUME_NAME);
        SetSavedVolume(VolumeSettingUI.BGM_VOLUME_NAME);
        SetSavedVolume(VolumeSettingUI.SE_VOLUME_NAME);
    }

    /// <summary>
    /// 保存してある音量を1つ取ってAudioMixerに入れる
    /// </summary>
    private void SetSavedVolume(string volumeName)
    {
        float volume = VolumeSettingUI.GetSavedVolume(volumeName);
        VolumeSettingUI.SetMixerVolume(_audioMixer, volumeName, volume);
    }
}
