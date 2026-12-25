using DG.Tweening;
using System;
using UnityEngine;


public class ActorDIElement : Actor<DropItemElement>, ICollectableDropItem
{
    private const float MarkerDiameter = 0.9f;

    [HideInInspector]
    public ElementType elementType;

    private ElementMarkerView _marker;
    private Tween _popTween;

    public override string physicsLayer => PhysicsLayers.Item;

    protected override void Awake()
    {
        base.Awake();

        _marker = _view.AddView<ElementMarkerView>();
    }

    public override void Init(DropItemElement role)
    {
        base.Init(role);

        elementType = role.elementType;
    }

    public override void Enter(int id, int sortingOrder, Action<ActorBase> onDied)
    {
        base.Enter(id, sortingOrder, onDied);

        // 마커 크기는 스케일이 1일 때 계산해야 하므로 팝 연출보다 먼저 호출
        _marker.Show(elementType, fixedDiameter: MarkerDiameter, pulse: true);
        PlayPop();
    }

    public void OnCollectedByPlayer(Player player)
    {
        player.element.AddElement(this);

        Die();
    }

    protected override void Die()
    {
        _popTween?.Kill();
        _popTween = null;
        transform.localScale = Vector3.one;     // 풀 재사용 대비

        _marker.Hide();

        base.Die();
    }

    private void PlayPop()
    {
        _popTween?.Kill();

        transform.localScale = Vector3.zero;
        _popTween = transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
