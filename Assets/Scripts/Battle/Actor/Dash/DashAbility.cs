using DG.Tweening;
using System;
using UnityEngine;


public class DashAbility
{
    private ActorBase _actor;

    private Tween _dashTween;
    private float _distance = 1f;
    private float _speed;
    public float speed => _speed;
    private int _maxCount;
    private int _currentCount;
    private float _cooldown;
    private float _cooldownTimer;

    private Func<Bounds> _getBounds;

    private bool _isOnCooldown => _cooldownTimer > 0f;
    private bool _isDashAvailable => _currentCount > 0 && !_isOnCooldown;

    public Action<float, float> onCooldownChanged;

    public event Action<Vector3> onDashStarted;

    public void InitDependencies(ActorBase actor)
    {
        _actor = actor;
    }

    public void Init(float speed, int count, float cooldown)
    {
        _speed = speed;
        _maxCount = count;
        _currentCount = count;
        _cooldown = cooldown;
        _cooldownTimer = 0f;
    }

    public void SetBounds(Func<Bounds> getBounds)
    {
        _getBounds = getBounds;
    }

    public void Update(float deltaTime)
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= deltaTime;
            if (_cooldownTimer <= 0f)
            {
                _currentCount = _maxCount;
                _cooldownTimer = 0f;
            }

            onCooldownChanged?.Invoke(_cooldownTimer, _cooldown);
        }
    }

    public void TryDash()
    {
        if (_isDashAvailable == false)
        {
            return;
        }

        _actor.state.SetState(ActorState.Dash);
    }

    public bool Dash(Transform transform, Vector2 lookDirection, Action callback)
    {
        if (_isDashAvailable == false)
        {
            return false;
        }

        // 횟수는 시작 시점에 차감 (Tween이 중단돼도 소모되도록)
        _currentCount--;
        if (_currentCount <= 0)
        {
            _cooldownTimer = _cooldown;
        }

        Vector3 startPos = transform.position;
        Vector3 targetPos = ClampToBounds(transform.position + (Vector3)lookDirection * _distance);

        _dashTween?.Kill();

        _dashTween = transform.DOMove(targetPos, _speed)
            .SetEase(Ease.Linear)
            .SetLink(transform.gameObject)
            .OnComplete(() =>
            {
                callback?.Invoke();
            });

        onDashStarted?.Invoke(startPos);

        return true;
    }

    /// <summary> 진행 중인 대시를 취소한다. Kill은 OnComplete를 호출하지 않는다 </summary>
    public void Cancel()
    {
        _dashTween?.Kill();
        _dashTween = null;
    }

    private Vector3 ClampToBounds(Vector3 pos)
    {
        if (_getBounds == null)
        {
            return pos;
        }

        Bounds bounds = _getBounds();
        if (bounds.size == Vector3.zero)
        {
            return pos;
        }

        // DirectionMove.ClampPosition과 같은 기준
        Vector2 extents = _actor.extents;
        pos.x = Mathf.Clamp(pos.x, bounds.min.x + extents.x, bounds.max.x - extents.x);
        pos.y = Mathf.Clamp(pos.y, bounds.min.y + extents.y, bounds.max.y - extents.y);

        return pos;
    }

    public void AddDistance(float value)
    {
        _distance += value;
    }

    public void AddMaxCount(int value)
    {
        _maxCount += value;
        _currentCount += value;
    }

    public void Refill()
    {
        _currentCount = _maxCount;
        _cooldownTimer = 0f;
        onCooldownChanged?.Invoke(0f, _cooldown);
    }
}
