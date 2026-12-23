using DG.Tweening;
using UnityEngine;


/// <summary>
/// 용병/몬스터 공용 스킬. 일반 클래스이며 SkillController가 Tick을 호출한다.
/// 사용 흐름: Windup(예고) → Fire(발사, fireCount회) → Active(지속 동작, 선택) → Recover(경직) → Idle
/// reloadTime은 "한 번 사용을 시작한 뒤 다음 사용을 시작할 수 있을 때까지"의 간격이다.
/// </summary>
public class Skill
{
    public enum Phase { Idle, Windup, Fire, Active, Recover }

    protected IBattleEnvironment _env;
    protected ActorBase _actor;
    protected SkillData _data;
    protected ActorBase _targetActor;

    private Phase _phase;
    private float _timer;
    private float _cooldown;
    private int _volleyIndex;
    private Tween _windupTween;

    public int Id => _data != null ? _data.id : 0;
    public Phase phase => _phase;
    public bool isActive { get; private set; }
    public bool isBusy => _phase != Phase.Idle;
    public bool blocksMove => _phase != Phase.Idle;
    public Transform target { get; private set; }

    protected int _fireCount => _data.fireCount;
    protected int _multiShotCount => _data.multiShotCount;
    protected float _shotDelay => _data.shotDelay;
    protected float _reloadTime => _data.reloadTime;
    protected float _spreadAngle => _data.spreadAngle;
    protected ProjectileDefinition[] _projectileData => _data.projectileData;

    /// <summary> 한 번 사용 시 Fire를 호출하는 횟수 </summary>
    protected virtual int VolleyCount => Mathf.Max(1, _fireCount);

    /// <summary> 발사 뒤 이어지는 지속 동작 시간(돌진 등). Fire에서 계산해도 된다. 0이면 바로 경직으로 넘어간다 </summary>
    protected virtual float ActiveDuration => 0f;

    public virtual void Init(ActorBase actor, SkillData data, IBattleEnvironment env)
    {
        _actor = actor;
        _data = data;
        _env = env;

        if (_projectileData != null)
        {
            foreach (var item in _projectileData)
            {
                if (item == null)
                {
                    continue;
                }

                var role = _env.GetProjectile(item.Id);
                _env.spawner.InitPool(role);
            }
        }

        _phase = Phase.Idle;
        isActive = false;
        _cooldown = 0f;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        _targetActor = newTarget != null ? newTarget.GetComponent<ActorBase>() : null;
    }

    /// <summary> 선택 대상이 되었는지. 활성화하면 쿨타임이 reloadTime부터 다시 시작한다. </summary>
    public void SetActive(bool active)
    {
        isActive = active;
        _cooldown = _reloadTime;
    }

    /// <summary> 사망, 재스폰 등으로 상태를 모두 비운다 </summary>
    public void Clear()
    {
        Cancel();

        isActive = false;
        _cooldown = 0f;
        target = null;
        _targetActor = null;
    }

    public bool CanUse()
    {
        if (isActive == false || _phase != Phase.Idle || _cooldown > 0f)
        {
            return false;
        }

        if (IsInRange() == false)
        {
            return false;
        }

        return CanUseExtra();
    }

    public bool TryBegin()
    {
        if (CanUse() == false)
        {
            return false;
        }

        _cooldown = _reloadTime;

        if (_data.windupTime > 0f)
        {
            _phase = Phase.Windup;
            _timer = _data.windupTime;
            OnWindupBegin();
        }
        else
        {
            StartFire();
        }

        return true;
    }

    public void Tick(float deltaTime)
    {
        if (isActive == true && IsCooldownTicking() == true)
        {
            _cooldown = Mathf.Max(0f, _cooldown - deltaTime);
        }

        switch (_phase)
        {
            case Phase.Windup:
                _timer -= deltaTime;
                if (_timer <= 0f)
                {
                    OnWindupEnd();
                    StartFire();
                }
                break;

            case Phase.Fire:
                UpdateFire(deltaTime);
                break;

            case Phase.Active:
                float step = Mathf.Min(deltaTime, _timer);
                OnActiveTick(step);
                _timer -= step;
                if (_timer <= 0f)
                {
                    OnActiveEnd();
                    StartRecover();
                }
                break;

            case Phase.Recover:
                _timer -= deltaTime;
                if (_timer <= 0f)
                {
                    _phase = Phase.Idle;
                }
                break;
        }
    }

    #region 확장 지점

    /// <summary> 파생 클래스의 추가 사용 조건 </summary>
    protected virtual bool CanUseExtra() => true;

    /// <summary> false인 동안은 쿨타임이 줄지 않는다 </summary>
    protected virtual bool IsCooldownTicking() => true;

    /// <summary> 발사 1회. 기본은 조준 방향으로 첫 투사체를 한 발 쏜다 </summary>
    protected virtual void Fire(int volleyIndex)
    {
        var projectile = SpawnProjectile(0);
        projectile?.Shot(_actor, GetAimDirection());
    }

    /// <summary> Active 단계에서 매 프레임 호출 (deltaTime은 남은 시간을 넘지 않는다) </summary>
    protected virtual void OnActiveTick(float deltaTime) { }

    protected virtual void OnActiveEnd() { }

    protected virtual void OnWindupBegin()
    {
        if (_data.windupScale > 1f)
        {
            _windupTween = _actor.transform.DOScale(_data.windupScale, _data.windupTime)
                .SetEase(Ease.InQuad)
                .SetLink(_actor.gameObject);
        }
    }

    protected virtual void OnWindupEnd()
    {
        _windupTween?.Kill();
        _windupTween = null;

        if (_data.windupScale > 1f)
        {
            _actor.transform.localScale = Vector3.one;
        }
    }

    #endregion

    #region 도우미

    protected ActorProjectile SpawnProjectile(int index = 0, Vector3? position = null)
    {
        if (_projectileData == null || index < 0 || index >= _projectileData.Length || _projectileData[index] == null)
        {
            return null;
        }

        var role = _env.GetProjectile(_projectileData[index].Id);
        if (role == null)
        {
            return null;
        }

        return _env.spawner.Spawn<ActorProjectile, ProjectileDefinition>(role, position ?? _actor.muzzlePos);
    }

    /// <summary> aimMode에 따른 기준 방향 </summary>
    protected Vector3 GetAimDirection()
    {
        switch (_data.aimMode)
        {
            case SkillAimMode.Target:
                if (target != null)
                {
                    Vector3 toTarget = target.position - _actor.transform.position;
                    toTarget.z = 0f;
                    if (toTarget.sqrMagnitude > 0.0001f)
                    {
                        return toTarget.normalized;
                    }
                }
                return _actor.muzzleDir;

            case SkillAimMode.Fixed:
                return Quaternion.Euler(0f, 0f, _data.angleOffset) * Vector3.right;

            default:
                return _actor.muzzleDir;
        }
    }

    protected float GetTargetDistance()
    {
        return target != null ? ((Vector2)(target.position - _actor.transform.position)).magnitude : float.MaxValue;
    }

    #endregion

    // range: 이 거리 이하일 때만 사용 / minRange: 이 거리 이상일 때만 사용 (0이면 각각 제한 없음)
    private bool IsInRange()
    {
        if (_data.range <= 0f && _data.minRange <= 0f)
        {
            return true;
        }

        if (target == null)
        {
            return false;
        }

        float distance = GetTargetDistance();
        if (_data.range > 0f && distance > _data.range)
        {
            return false;
        }

        return distance >= _data.minRange;
    }

    private void StartFire()
    {
        _phase = Phase.Fire;
        _timer = 0f;
        _volleyIndex = 0;

        UpdateFire(0f);
    }

    private void UpdateFire(float deltaTime)
    {
        _timer -= deltaTime;

        while (_phase == Phase.Fire && _timer <= 0f)
        {
            Fire(_volleyIndex);
            _volleyIndex++;

            if (_volleyIndex >= VolleyCount)
            {
                FinishFire();
            }
            else
            {
                _timer += _shotDelay;
            }
        }
    }

    private void FinishFire()
    {
        float duration = ActiveDuration;
        if (duration > 0f)
        {
            _phase = Phase.Active;
            _timer = duration;
        }
        else
        {
            StartRecover();
        }
    }

    private void StartRecover()
    {
        if (_data.recoverTime > 0f)
        {
            _phase = Phase.Recover;
            _timer = _data.recoverTime;
        }
        else
        {
            _phase = Phase.Idle;
        }
    }

    private void Cancel()
    {
        if (_phase == Phase.Active)
        {
            OnActiveEnd();
        }

        _phase = Phase.Idle;
        _timer = 0f;
        OnWindupEnd();
    }
}
