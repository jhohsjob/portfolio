using System;
using UnityEngine;


public abstract class Actor<TRole> : ActorBase where TRole : RoleBase
{
    protected IMoveBehaviour _moveBehaviour;
    public IMoveBehaviour moveBehaviour => _moveBehaviour;

    protected override void Awake()
    {
        base.Awake();
    }

    protected virtual void Update()
    {
        if (_state.HasState(ActorState.Move))
        {
            _moveBehaviour?.UpdateMove();
        }
    }

    public sealed override void Init(RoleBase role)
    {
        if (role is not TRole typedRole)
        {
            return;
        }

        Init(typedRole);
    }

    public virtual void Init(TRole role)
    {
        base.Init(role);

        _view.Initialize(this, role);

        _moveBehaviour = MoveBehaviourFactory.Create(role.moveType);
        _moveBehaviour?.Init(this);
    }

    public override void Enter(int id, int sortingOrder, Action<ActorBase> onDied)
    {
        Bind();

        SetID(id);
        
        this.onDied += onDied;

        _state.SetState(ActorState.Idle);
        _state.onStateChanged += OnStateChanged;

        if (stat.defensive.maxHp > 0f)
        {
            _hpState.Enter(stat.defensive.maxHp);
            _hpState.onChanged += OnHpChanged;
        }

        _view.Enter(sortingOrder);
    }

    public override void BeHit(float damage)
    {
        _hpState?.Damage(damage);

        _view.PlayFlash();
    }

    protected override void Die()
    {
        Unbind();

        _moveBehaviour?.Clear();

        base.Die();

        _state.Clear();
        _hpState.Clear();

        SetID(0);

        _view.Die();

        Release();
    }

    protected virtual void Bind()
    {
        _view.Bind();
        _view.onBodyTriggerEnter += OnBodyTriggerEnter;
        _view.onBodyTriggerStay += OnBodyTriggerStay;
        _view.onVisibleChanged += OnVisibleChanged;
    }

    protected virtual void Unbind()
    {
        _view.onBodyTriggerEnter -= OnBodyTriggerEnter;
        _view.onBodyTriggerStay -= OnBodyTriggerStay;
        _view.onVisibleChanged -= OnVisibleChanged;
        _view.Unbind();
    }


    private void SetID(int id)
    {
        Id = id;

        gameObject.name = roleName + "_" + Id;
    }

    public override void ResetCollider(float time = 0.5f)
    {
        _view.ResetCollider(time);
    }

    public override void SetMoving(bool isMoving)
    {
        _view.MoveAnimation(isMoving);
    }

    public override void SetLookDirection(Quaternion lookDirection)
    {
        _view.SetLookDirection(lookDirection);
    }

    public override void SetFlip(Vector2 dir)
    {
        _view.SetFlip(dir);
    }

    public virtual void OnHpChanged(ChangeHpData data)
    {
        _view.SetHp(data);
        if (data.remainHp == 0)
        {
            _state.SetState(ActorState.Die);
        }
    }

    protected virtual void OnStateChanged(ActorState state)
    {
        if (state == ActorState.Die)
        {
            Die();
        }
    }

    protected virtual void OnBodyTriggerEnter(Body other) { }

    protected virtual void OnBodyTriggerStay(Body other) { }

    private void OnVisibleChanged(bool isVisible)
    {
        if (isVisible == true)
        {
            var data = _hpState.GetCurrentData();
            _view.SetHp(data);
        }
    }
}
