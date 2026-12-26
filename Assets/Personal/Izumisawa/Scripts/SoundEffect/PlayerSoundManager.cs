using System.Collections.Generic;
using R3;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーが音を吸ったり貼り付けたりするスクリプト
/// </summary>
public class PlayerSoundManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private GameObject _player;

    [Header("音を吸ったり与えたりしないオブジェクトのレイヤー")]
    [SerializeField] private LayerMask ignoreLayers;
        
    private List<SoundEffect> _soundEffects = new List<SoundEffect>();
    [Header("音の最大数")]
    [SerializeField] private int _soundEffectLimit;
    private int _nowSound;

    private void Update()
    {
        //qキー、eキーで選択中の音を変更
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if(_nowSound > 0)
            {
                _nowSound--;
            }
            else
            {
                _nowSound = _soundEffects.Count - 1;
            }
        }
        else if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if(_nowSound < _soundEffects.Count)
            {
                _nowSound++;
            }
            else
            {
                _nowSound = 0;
            }
        }

        //rキーで音を消す
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RemoveSoundEffect();
        }

        //左クリックしたときに音を吸う
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, ~ignoreLayers);

            if (hit.collider != null && hit.collider.GetComponent<SoundEffect>() != null && _soundEffects.Count <= _soundEffectLimit)
            {
                GetSoundEffect(hit.collider.GetComponent<SoundEffect>());
                Destroy(hit.collider.GetComponent<SoundEffect>());
            }
        }

        //右クリックした時に音を渡す
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, ~ignoreLayers);

            if (hit.collider != null && hit.collider.GetComponent<SoundEffect>() != null)
            {
                hit.collider.gameObject.AddComponent(_soundEffects[_nowSound].GetType());
                RemoveSoundEffect();
            }
        }
    }



    /// <summary>
    /// サウンドエフェクトを取得する
    /// </summary>
    public void GetSoundEffect(SoundEffect effect)
    {
        foreach (var e in SoundEffectMaster.Instance.SoundEffects)
        {
            if (e != null && e.GetType() == effect.GetType())
            {
                _player.AddComponent(effect.GetType());
                _soundEffects.Add(effect);
                break;
            }
        }
    }

    /// <summary>
    /// サウンドエフェクトを消す
    /// </summary>
    public void RemoveSoundEffect()
    {
        Destroy(_player.GetComponent(_soundEffects[_nowSound].GetType()));
    }
}