using UnityEngine;
using UnityEngine.InputSystem;

public class GetSound : MonoBehaviour
{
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
                            Debug.Log("å¯â Ç™ê›íËÇ≥ÇÍÇƒÇ¢Ç»Ç¢ÇÊ");
                            break;

                        case SoundKind.Fuwa:
                            if (HasSound.SoundSkills.Length < 2)
                            {
                                Debug.Log("FuwaÇâÒé˚ÇµÇ‹ÇµÇΩ");
                            }
                            break;
                    }
                }
            }
        }
    }
}
