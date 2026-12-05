using DG.Tweening;
using UnityEngine;


public class ElementMarkerView : ActorSubView
{
    private static Sprite _ringSprite;

    private Transform _ringTf;
    private SpriteRenderer _ring;
    private Tween _pulse;

    private void Awake()
    {
        var go = new GameObject("ElementMarker");
        _ringTf = go.transform;
        _ringTf.SetParent(transform, false);

        _ring = go.AddComponent<SpriteRenderer>();
        _ring.sprite = GetRingSprite();

        go.SetActive(false);
    }

    private void OnDestroy()
    {
        _pulse?.Kill();
    }

    /// <param name="fixedDiameter">0이면 body 렌더러 크기를 기준으로 계산. 파티클 body 등은 고정값을 지정</param>
    public void Show(ElementType type, float sizeMultiplier = 1.3f, float fixedDiameter = 0f, bool pulse = false)
    {
        Hide();

        if (type == ElementType.None || _renderer == null)
        {
            return;
        }

        var color = ElementPalette.Get(type);
        color.a = 0.9f;
        _ring.color = color;
        _ring.sortingLayerID = _renderer.sortingLayerID;
        _ring.sortingOrder = _renderer.sortingOrder - 1;

        bool useFixed = fixedDiameter > 0f;

        float diameter = useFixed
            ? fixedDiameter
            : Mathf.Max(_renderer.bounds.size.x, _renderer.bounds.size.y) * sizeMultiplier;

        float scale = diameter / Mathf.Max(0.0001f, transform.lossyScale.x);

        _ringTf.localScale = Vector3.one * scale;
        _ringTf.position = useFixed ? _renderer.transform.position : _renderer.bounds.center;
        _ringTf.gameObject.SetActive(true);

        if (pulse)
        {
            _pulse = _ringTf.DOScale(scale * 1.25f, 0.6f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }
    }

    public void Hide()
    {
        _pulse?.Kill();
        _pulse = null;

        if (_ringTf != null)
        {
            _ringTf.gameObject.SetActive(false);
        }
    }

    // 1유닛 크기의 링 + 옅은 내부 채움 (PPU = 텍스처 크기)
    private static Sprite GetRingSprite()
    {
        if (_ringSprite != null)
        {
            return _ringSprite;
        }

        const int size = 64;

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };

        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;

                float ring = Mathf.Clamp01(1f - Mathf.Abs(d - 0.85f) / 0.1f);
                float fill = d < 0.85f ? 0.18f : 0f;

                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Max(ring, fill) * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        _ringSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        _ringSprite.hideFlags = HideFlags.HideAndDontSave;

        return _ringSprite;
    }
}