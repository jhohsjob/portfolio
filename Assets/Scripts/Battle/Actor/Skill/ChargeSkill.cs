using UnityEngine;


/// <summary>
/// 예고 후 목표 방향으로 직선 돌진한다. 방향과 거리는 돌진 시작 시점에 고정되므로 옆으로 피할 수 있다.
/// windupTime/windupScale: 예고, chargeSpeed: 속도, chargeOvershoot: 목표 지점을 지나치는 거리, recoverTime: 돌진 후 경직
/// range/minRange: 돌진을 시작하는 거리 구간. 사용 중에는 Enemy가 이동을 멈춘다.
/// </summary>
public class ChargeSkill : Skill
{
    private Vector3 _direction;
    private float _duration;

    protected override int VolleyCount => 1;
    protected override float ActiveDuration => _duration;

    protected override void Fire(int volleyIndex)
    {
        _duration = 0f;

        if (target == null)
        {
            return;
        }

        Vector3 toTarget = target.position - _actor.transform.position;
        toTarget.z = 0f;

        float distance = toTarget.magnitude;
        if (distance < 0.0001f)
        {
            return;
        }

        _direction = toTarget / distance;
        _actor.SetFlip(_direction);

        _duration = (distance + _data.chargeOvershoot) / Mathf.Max(0.01f, _data.chargeSpeed);
    }

    protected override void OnActiveTick(float deltaTime)
    {
        _actor.transform.Translate(_direction * _data.chargeSpeed * deltaTime);
    }

    protected override void OnActiveEnd()
    {
        _duration = 0f;
    }
}
