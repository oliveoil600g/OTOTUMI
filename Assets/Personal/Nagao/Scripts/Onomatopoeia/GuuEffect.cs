using UnityEngine;
using DG.Tweening;
/// <summary>
/// ぐーぐーの擬音エフェクトにつけるスクリプト
/// </summary>
public class GuuEffect : MonoBehaviour
{
    [Header("アニメーション設定")]
    [SerializeField] float moveDistance = 2f;
    [SerializeField] float duration = 1f;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // 上に移動
        transform.DOMoveY(
            transform.position.y + moveDistance,
            duration
        );

        // フェードアウト
        spriteRenderer.DOFade(0f, duration)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}