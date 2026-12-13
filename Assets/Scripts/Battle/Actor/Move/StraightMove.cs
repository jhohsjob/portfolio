using UnityEngine;


public class StraightMove : IMoveBehaviour
{
    private ActorBase _actor;
    private float _moveDistance;

    public void Init(ActorBase actor)
    {
        _actor = actor;
        _moveDistance = 0;
    }

    public void UpdateMove()
    {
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
