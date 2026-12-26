using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// SoundEffect‚ÌMaster
/// </summary>
public class SoundEffectMaster : MonoBehaviour
{
    public static SoundEffectMaster Instance { get; private set; }

    [SerializeField] private List<SoundEffect> soundEffects = new List<SoundEffect>();

    private void Awake()
    {
        Instance = this;
    }

    public IReadOnlyList<SoundEffect> SoundEffects => soundEffects;
}
