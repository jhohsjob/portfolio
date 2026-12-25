using UnityEngine;


public class GroundZoneMove : IMoveBehaviour
{
    // 기본 물리 스텝(0.02초)보다 길게 꺼야 Exit/Enter가 발생한다
    private const float RetriggerOffTime = 0.05f;

    private ActorBase _actor;
    private float _timer;
    private float _damageTimer;
    private float _damageDelay = 0.5f;

    public void Init(ActorBase actor)
    {
        _actor = actor;
        _timer = 0f;
        _damageTimer = 0f;

        //var pos = _actor.transform.position;
        //_actor.transform.position = pos;
    }

    public void UpdateMove()
    {
        _timer += Time.deltaTime;

        if (_timer >= _actor.distance)
        {
            _actor.state.SetState(ActorState.Die);
        }

        _damageTimer += Time.deltaTime;
        if (_damageTimer >= _damageDelay)
        {
            _actor.ResetCollider(RetriggerOffTime);
            _damageTimer = 0f;
        }
    }

    public void Clear()
    {
        _timer = 0f;
        _damageTimer = 0f;
    }
}
