using UnityEngine;

/// <summary>
/// オブジェクトにつける効果音の種類を決めるスクリプト
/// </summary>
public class SoundRepresent : MonoBehaviour
{
    [Header("効果音の種類")]
    [SerializeField]
    public SoundKind SoundKind;
}
