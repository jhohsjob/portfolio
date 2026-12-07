using DG.Tweening;
using UnityEngine;


// 시전 위치에서 퍼져 나가며 사라지는 링. 일회성이라 풀링 없이 생성 후 파괴한다.
public static class ElementBurstView
{
    private const float Duration = 0.35f;

    public static void Play(Vector3 position, float radius, Color color)
    {
        var go = new GameObject("ElementBurst");
        go.transform.position = position;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ElementMarkerView.GetRingSprite();
        sr.sortingOrder = 5000;     // 항상 위

        color.a = 0.9f;
        sr.color = color;

        // 링 스프라이트는 1유닛 지름이므로 scale = 지름
        float diameter = radius * 2f;
        go.transform.localScale = Vector3.one * (diameter * 0.3f);

        go.transform.DOScale(diameter, Duration).SetEase(Ease.OutCubic).SetLink(go);
        sr.DOFade(0f, Duration).SetEase(Ease.InQuad).SetLink(go).OnComplete(() => Object.Destroy(go));
    }
}