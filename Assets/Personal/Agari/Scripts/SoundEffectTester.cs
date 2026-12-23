using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// キーで効果を試す
/// </summary>
public class SoundEffectTester : MonoBehaviour
{
    [SerializeField] private GuuguuEffect _guuguuTarget;

    [SerializeField] private BoyonEffect _boyonTarget;

    /// <summary>
    /// Gでぐーぐー Bでボヨンッ
    /// </summary>
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (PauseManager.IsPaused)
        {
            return;
        }

        if (Keyboard.current.gKey.wasPressedThisFrame && _guuguuTarget != null)
        {
            _guuguuTarget.ApplyGuuguuEffect();
        }

        if (Keyboard.current.bKey.wasPressedThisFrame && _boyonTarget != null)
        {
            _boyonTarget.ApplyBoyonEffect();
        }
    }
}
