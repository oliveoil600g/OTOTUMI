using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeSystem : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] Image fade;
    [Tooltip("フェードにかかる時間")] public float fadeDuration=0.5f;
    [Tooltip("目標のアルファ値")] public float fadeValue=0.3f;


    public static FadeSystem Instance { get; private set; }

    private void Awake()
    {
        if(Instance!=null &&Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    /// <summary>
    /// フェードスタート
    /// </summary>
    public void Fade()
    {
        fade.DOKill();
        fade.DOFade(fadeValue,fadeDuration);
    }
}
