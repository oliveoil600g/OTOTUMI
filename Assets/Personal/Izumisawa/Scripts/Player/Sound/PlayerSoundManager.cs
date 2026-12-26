using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerSoundManager : MonoBehaviour
{
    private GameObject _player;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("a");

                if(hit.collider.gameObject.GetComponent<BasaEffect>() != null)
                {
                    _player.AddComponent<BasaEffect>();
                }
            }
        }
    }

    /// <summary>
    /// サウンドエフェクトを取得する(現在１種類だから使わない)
    /// </summary>
    public void GetSoundEffect()
    {

    }

    /// <summary>
    /// サウンドエフェクトを消す
    /// </summary>
    public void RemoveSoundEffect()
    {
        if(_player.GetComponent<BasaEffect>() != null)
        {
            Destroy(_player.GetComponent<BasaEffect>());
        }
    }
}