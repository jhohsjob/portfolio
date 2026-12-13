using UnityEngine;


public class HomingMove : IMoveBehaviour
{
    private ActorBase _actor;
    private Transform _target;
    private float _moveDistance;

    public void Init(ActorBase actor)
    {
        _actor = actor;
        _moveDistance = 0;
    }

    public void Setup(Transform target)
    {
        _target = target;
    }

    public void UpdateMove()
    {
        if (_target == null)
        {
            _actor.state.SetState(ActorState.Die);
            return;
        }

        Vector3 dir = (_target.position - _actor.transform.position).normalized;
        _actor.dir = Vector3.Lerp(_actor.dir, dir, Time.deltaTime * 5f);

        Vector3 moveStep = _actor.dir * _actor.moveSpeed * Time.deltaTime;
        _actor.transform.Translate(moveStep);

        _moveDistance += moveStep.magnitude;
        if (_moveDistance > _actor.distance)
        {
            _actor.state.SetState(ActorState.Die);
        }
    }

    public void Clear()
    {
        _moveDistance = 0;
    }
}
