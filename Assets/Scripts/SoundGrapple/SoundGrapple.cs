using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// サウンドを取得,貼り付けるスクリプト
/// </summary>

public class SoundGrapple : MonoBehaviour
{
    private SoundKind _hasSound;

    private void Start()
    {
        _hasSound = SoundKind.None;
    }
    private void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;
        if (Mouse.current.rightButton.wasPressedThisFrame)
        { 
            if (Physics.Raycast(ray, out hit))
            {
                SoundRepresent represent = hit.collider.GetComponent<SoundRepresent>();

                if (represent != null)
                {
                    switch (represent.SoundKind)
                    {
                        case SoundKind.None:
                            Debug.Log("効果が設定されていないよ");
                            break;

                        case SoundKind.Fuwa:
                            _hasSound = represent.SoundKind;
                            ReceiptInventory();
                            break;
                    }
                }
            }
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(ray, out hit))
            {

            }
        }
    }

    void ReceiptInventory()
    {
        if (HasSound.CurrentSkillCount >= HasSound.SkillCounter)
        {
            Debug.Log("インベントリがいっぱいだよ");
            return;
        }

        HasSound.SoundSkills[HasSound.CurrentSkillCount] = _hasSound;

        HasSound.CurrentSkillCount++;

        Debug.Log($"インベントリ{HasSound.CurrentSkillCount}に追加した");
    }

}
