using UnityEngine;


public class ChaseTargetMove : IMoveBehaviour, ITargetMove
{
    // 멀리 있을 때는 플레이어 주변의 개인별 슬롯 쪽으로 접근하고, 가까워질수록 플레이어 중심으로 수렴한다.
    // 최종 접촉(피해 판정)은 항상 플레이어 중심 기준이라 보장된다.
    private const float SlotRadius = 1.5f;      // 접근 경로를 벌리는 반경
    private const float SlotNear = 1f;          // 이 거리 이하에서는 오프셋 0 (플레이어를 직접 향함)
    private const float SlotFade = 2f;          // SlotNear ~ SlotNear+SlotFade 구간에서 오프셋이 서서히 커짐

    private ActorBase _actor;
    private Transform _target;

    private float _stopDistance;

    private Vector3 _moveDirection;

    private Vector3 _slotOffset;

    public void Init(ActorBase actor)
    {
        _actor = actor;
    }

    public void Setup(Transform target, float stopDistance)
    {
        _target = target;
        _stopDistance = stopDistance;

        // 풀에서 재사용될 때마다 새 슬롯 각도를 뽑는다
        float angle = Random.value * Mathf.PI * 2f;
        _slotOffset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * SlotRadius;
    }

    public void UpdateMove()
    {
        if (_actor == null || _target == null)
        {
            return;
        }

        UpdateDirection();
        Move();
    }

    public void Clear()
    {
        _target = null;
    }

    private void UpdateDirection()
    {
        Vector3 actorPos = _actor.transform.position;
        Vector3 targetPos = _target.position;

        float dist = Vector3.Distance(actorPos, targetPos);
        float t = Mathf.Clamp01((dist - SlotNear) / SlotFade);

        Vector3 aim = targetPos + _slotOffset * t;

        _moveDirection = (aim - actorPos).normalized;

        //_actor.body.FlipX(_moveDirection.x);
        _actor.SetFlip(_moveDirection);
    }

    private void Move()
    {
        // 정지 판정은 오프셋이 아닌 실제 플레이어까지의 거리 기준
        float distance = Vector3.Distance(_actor.transform.position, _target.position);
        if (distance <= _stopDistance)
        {
            return;
        }

        _actor.transform.Translate(_moveDirection * _actor.moveSpeed * Time.deltaTime);
    }
}
