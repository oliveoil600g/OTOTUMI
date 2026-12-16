using UnityEngine;

/// <summary>
/// 現在取得している音を保存するインベントリ
/// </summary>

public class HasSound : MonoBehaviour
{
    public static int SkillCounter = 2;

    public static int CurrentSkillCount = 0;

    public static SoundKind[] SoundSkills = new SoundKind[SkillCounter];

    /// <summary>
    /// サウンドを追加する関数
    /// </summary>
    /// <param name="soundKind">追加する音の種類</param>
    /// <returns></returns>
    public static bool AddSound(SoundKind soundKind)
    {
        if (CurrentSkillCount >= SkillCounter)
        {
            Debug.Log("インベントリに空きがない");
            return false;
        }

        SoundSkills[CurrentSkillCount] = soundKind;
        CurrentSkillCount++;

        return true;
    }

    /// <summary>
    /// 使用したサウンドを削除する関数
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static SoundKind RemoveSound(int index)
    {
        if (index < 0 || index >= CurrentSkillCount)
        {
            return SoundKind.None;
        }

        SoundKind removedSound = SoundSkills[index];

        // 後ろの要素を前に詰める
        for (int i = index; i < CurrentSkillCount - 1; i++)
        {
            SoundSkills[i] = SoundSkills[i + 1];
        }

        CurrentSkillCount--;

        SoundSkills[CurrentSkillCount] = SoundKind.None;

        return removedSound;
    }
}
