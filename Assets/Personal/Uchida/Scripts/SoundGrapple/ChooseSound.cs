using UnityEngine;
using UnityEngine.InputSystem;

public class ChooseSound : MonoBehaviour
{
    public static SoundKind NowSkill;
    public static int SkillNumber;
    private void Update()
    {
        if (HasSound.SoundSkills != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            NowSkill = HasSound.SoundSkills[1];
            SkillNumber = 1;
        }
        if (HasSound.SoundSkills != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            NowSkill = HasSound.SoundSkills[0];
            SkillNumber = 0;
        }
    }
    public void UseSound()
    {
        
    }
}
