using System;
using UnityEngine;


public abstract class ActorBase : MonoBehaviour
{
    public int Id { get; protected set; }
    public int roleId { get; protected set; }
    public string roleName { get; protected set; }
    public Team team { get; protected set; }

    public ActorStat stat { get; protected set; }
    public virtual float moveSpeed => stat.utility.moveSpeed;
    public Vector3 dir { get; set; }
    public float distance { get; set; }
    public Vector2 extents => _view != null ? _view.extents : Vector2.zero;
    public Vector3 muzzlePos => _view != null ? _view.muzzlePos : Vector3.zero;
    public Vector3 muzzleDir => _view != null ? _view.muzzleDir : Vector3.zero;

    /// <summary> 겹쳐 있는 동안(Stay) 트리거 판정이 필요한 액터만 true </summary>
    public virtual bool receiveTriggerStay => false;
    /// <summary> body에 적용할 물리 레이어 이름. null이면 변경하지 않음 </summary>
    public virtual string physicsLayer => null;

    protected ActorStateModel _state;
    public ActorStateModel state => _state;
    protected HpState _hpState;
    protected ActorView _view;

    public event Action<ActorBase> onDied;
    public Action<ActorBase> onRelease;

    protected virtual void Awake()
    {
        _state = new ActorStateModel();
        _hpState = new HpState();
        _view = gameObject.AddComponent<ActorView>();
    }

    public virtual void Init(RoleBase role)
    {
        roleId = role.Id;
        roleName = role.name;

        stat = new ActorStat(role.stat);
    }

    protected virtual void Die()
    {
        onDied?.Invoke(this);
        onDied = null;
    }

    protected void Release()
    {
        var release = onRelease;
        onRelease = null;
        release?.Invoke(this);
    }

    public abstract void Enter(int id, int sortingOrder, Action<ActorBase> onDied);
    public abstract void BeHit(float damage);
    public abstract void ResetCollider(float time = 0.5f);

    public abstract void SetMoving(bool isMoving);
    public abstract void SetLookDirection(Quaternion lookDirection);
    public abstract void SetFlip(Vector2 dir);
}
