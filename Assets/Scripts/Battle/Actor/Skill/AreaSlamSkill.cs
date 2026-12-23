using DG.Tweening;
using UnityEngine;


/// <summary>
/// 제자리 범위 공격. 예고 동안 원이 areaRadius까지 커지고, 발사 시점에 원 안에 있으면 피해를 입는다.
/// range는 공격을 시작하는 거리, areaDamageMultiplier는 피해 배율
/// </summary>
public class AreaSlamSkill : Skill
{
    private static readonly Color TelegraphColor = new Color(1f, 0.2f, 0.2f);

    private SpriteRenderer _telegraph;
    private Tween _telegraphTween;

    protected override int VolleyCount => 1;

    protected override void OnWindupBegin()
    {
        base.OnWindupBegin();

        ShowTelegraph();
    }

    protected override void OnWindupEnd()
    {
        base.OnWindupEnd();

        HideTelegraph();
    }

    protected override void Fire(int volleyIndex)
    {
        float radius = _data.areaRadius;

        ElementBurstView.Play(_actor.transform.position, radius, TelegraphColor);

        if (CanHit(_targetActor) == false || GetTargetDistance() > radius)
        {
            return;
        }

        var request = new DamageRequest(_actor.stat, _targetActor.stat, _data.areaDamageMultiplier);
        _targetActor.BeHit(DamageCalculator.Calculate(request).damage);
    }

    // 예고 원이 타격 범위까지 커진다
    private void ShowTelegraph()
    {
        EnsureTelegraph();

        float full = _data.areaRadius * 2f / Mathf.Max(0.0001f, _actor.transform.lossyScale.x);

        var color = TelegraphColor;
        color.a = 0.9f;
        _telegraph.color = color;

        _telegraph.transform.localScale = Vector3.one * full * 0.2f;
        _telegraph.gameObject.SetActive(true);

        _telegraphTween?.Kill();
        _telegraphTween = _telegraph.transform.DOScale(full, _data.windupTime)
            .SetEase(Ease.Linear)
            .SetLink(_telegraph.gameObject);
    }

    private void EnsureTelegraph()
    {
        if (_telegraph != null)
        {
            return;
        }

        var go = new GameObject("AttackTelegraph");
        go.transform.SetParent(_actor.transform, false);

        _telegraph = go.AddComponent<SpriteRenderer>();
        _telegraph.sprite = ElementMarkerView.GetRingSprite();
        _telegraph.sortingOrder = 5;

        go.SetActive(false);
    }

    private void HideTelegraph()
    {
        _telegraphTween?.Kill();
        _telegraphTween = null;

        if (_telegraph != null)
        {
            _telegraph.gameObject.SetActive(false);
        }
    }

    // 사망한 액터는 상태가 None이 되고, 대시 중에는 무적이다
    private static bool CanHit(ActorBase victim)
    {
        if (victim == null)
        {
            return false;
        }

        var state = victim.state.current;
        return state != ActorState.None && state != ActorState.Die && state != ActorState.Dash;
    }
}
