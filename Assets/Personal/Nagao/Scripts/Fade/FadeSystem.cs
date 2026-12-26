using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeSystem : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] Image fade;

    private float _fadeOut=1f;
    private float _fadeIn=0f;


    public static FadeSystem Instance { get; private set; }

    private void Awake()
    {
        if(Instance!=null &&Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (fade != null)
        {
            Color c = fade.color;
            c.a = 0f;
            fade.color = c;
        }
    }
    /// <summary>
    /// フェードインスタート
    /// </summary>
    public Tween FadeIn(float fadeDuration)
    {
        fade.DOKill();
        return fade.DOFade(_fadeIn,fadeDuration);
    }
    /// <summary>
    /// フェードアウトスタート
    /// </summary>
    public Tween FadeOut(float fadeDuration)
    {
        fade.DOKill();
        return fade.DOFade(_fadeOut, fadeDuration);
    }
    public Sequence Fade([Tooltip("フェードするまでの時間")]float fadeDuration,
                        [Tooltip("フェードをまつ時間")]float waitDuration = 0.2f)
    {
        return DOTween.Sequence()
            .Append(FadeOut(fadeDuration))
            .AppendInterval(waitDuration)
            .Append(FadeIn(fadeDuration));
    }

}
