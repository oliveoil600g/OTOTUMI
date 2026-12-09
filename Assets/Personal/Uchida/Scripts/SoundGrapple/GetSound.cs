using UnityEngine;
using UnityEngine.InputSystem;

public class GetSound : MonoBehaviour
{
    private SoundKind _hasSound;

    private void Start()
    {
        _hasSound = SoundKind.None;
    }
    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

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
    }

    void ReceiptInventory()
    {
        if (HasSound.SoundSkills.Length == HasSound.SkillCounter)
        {
            Debug.Log("インベントリがいっぱいだよ");
        }
        else if (HasSound.SoundSkills.Length == 0)
        {
            Debug.Log("インベントリ１に追加した");
            HasSound.SoundSkills[0] = _hasSound;
        }
        else if (HasSound.SoundSkills.Length == 1)
        {
            Debug.Log("インベントリ２に追加した");
            HasSound.SoundSkills[1] = _hasSound;
        }
    }
}
