using UnityEngine;


// 속성 색상의 단일 출처. 몬스터 마커, 드롭, UI가 함께 사용한다.
public static class ElementPalette
{
    public static Color Get(ElementType type)
    {
        return type switch
        {
            ElementType.Water => new Color(0.30f, 0.75f, 1.00f),
            ElementType.Nature => new Color(0.40f, 0.90f, 0.35f),
            ElementType.Fire => new Color(1.00f, 0.45f, 0.20f),
            _ => Color.white
        };
    }
}