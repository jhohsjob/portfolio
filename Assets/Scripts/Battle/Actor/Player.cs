using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class Player : Actor<Mercenary>
{
    public class Deps
    {
        public IAssetService assetService;
        public ElementCatalog elementCatalog;
        public IBattleEnvironment env;
    }


    private const float InvincibleTime = 0.5f;

    private Deps _deps;

    private Mercenary _mercenary;

    private PlayerEffectReceiver _effects;
    private PlayerElementController _elements;

    public ElementCollector element => _elements.collector;

    private DashAbility _dash;
    public DashAbility dash => _dash;
    private DashTrailSpawner _dashTrail;
    private SkillController _skill;

    private IInputSource _inputSource;
    public IInputSource inputSource => _inputSource;

    private float _invincibleUntil;
    public bool isInvincible => Time.time < _invincibleUntil;

    public override float moveSpeed => stat.utility.moveSpeed + (_effects?.additionalMoveSpeed ?? 0f);
    public override string physicsLayer => PhysicsLayers.Player;

    public event Action<int> onGoldCollected;

    protected override void Awake()
    {
        base.Awake();

        team = Team.Player;

        _dash = new DashAbility();
        _inputSource = new PlayerInputSource();

        var dashView = gameObject.AddComponent<ActorDashView>();
        _view.AddView(dashView);
    }

    private void OnDestroy()
    {
        _dash?.Cancel();
        _elements?.Unbind();
        _dashTrail?.Dispose();
    }

    protected override void Update()
    {
        _dash?.Update(Time.deltaTime);

        if (_effects != null && CanAct())
        {
            _effects.UpdateRegen(Time.deltaTime);
        }

        _inputSource?.UpdateInput();
        _skill?.Update(Time.deltaTime);

        base.Update();
    }

    public void InitDependencies(Deps deps)
    {
        _deps = deps;
        _dash.InitDependencies(this);
    }

    public override void Init(Mercenary role)
    {
        base.Init(role);

        _mercenary = role;

        _deps.assetService.LoadMaterial("DashMat", mat =>
        {
            var dashView = _view.GetView<ActorDashView>();
            dashView.SetMaterial(mat);
        });

        CreateSkill(role.skillDataList);
        _dash.Init(role.dashSpeed, role.dashCount, role.dashCooldown);

        // stat은 base.Init 이후에 생성되므로 그 뒤에 조립한다
        _dashTrail?.Dispose();
        _dashTrail = new DashTrailSpawner(_dash, this, _deps.env);

        _effects = new PlayerEffectReceiver(new PlayerEffectReceiver.Deps
        {
            stat = stat,
            hpState = _hpState,
            dash = _dash,
            skill = _skill,
            dashTrail = _dashTrail,
        });

        _elements = new PlayerElementController(new PlayerElementController.Deps
        {
            elementCatalog = _deps.elementCatalog,
            env = _deps.env,
            effectTarget = _effects,
            stat = stat,
            owner = transform,
            canAct = CanAct,
        });
        _elements.Init();
    }

    public override void Enter(int id, int sortingOrder, Action<ActorBase> onDied)
    {
        base.Enter(id, sortingOrder, onDied);

        _invincibleUntil = 0f;
    }

    public override void BeHit(float damage)
    {
        if (_state.HasState(ActorState.Die) || isInvincible)
        {
            return;
        }

        _invincibleUntil = Time.time + InvincibleTime;

        base.BeHit(damage);
    }

    protected override void Die()
    {
        _dash.Cancel();

        _view.DeadAnimation();

        base.Die();
    }

    protected override void Bind()
    {
        base.Bind();

        _elements?.Bind();
    }

    protected override void Unbind()
    {
        base.Unbind();

        _elements?.Unbind();
    }

    private void CreateSkill(List<SkillData> skillDataList)
    {
        List<Skill> skills = new();

        foreach (var skillData in skillDataList)
        {
            var skill = SkillFactory.Create(skillData.behaviourType);
            skill.Init(this, skillData, _deps.env);
            skills.Add(skill);
        }

        _skill = new SkillController(new LevelSkillPolicy(), CanAct);
        _skill.Init(skills);
    }

    private bool CanAct()
    {
        return _state.HasState(ActorState.Die) == false && _deps.env.state.IsRunning();
    }

    public void AddGold(int gold)
    {
        onGoldCollected?.Invoke(gold);
    }

    #region Input

    private void ApplyMoveInput(Vector2 value)
    {
        if (_inputSource is PlayerInputSource input)
        {
            input.OnMove(value);
        }

        // 대시 중에는 상태를 바꾸지 않는다. 대시 완료 콜백이 최신 입력으로 Idle/Move를 결정한다.
        if (_state.HasState(ActorState.Dash))
        {
            return;
        }

        _state.SetState(_inputSource.MoveDirection == Vector2.zero ? ActorState.Idle : ActorState.Move);
    }

    public void HandleJoystickAction(Vector2 value)
    {
        ApplyMoveInput(value);
    }

    public void HandleDashAction()
    {
        _dash.TryDash();
    }

    public void HandleElementUpgradeAction(ElementType type)
    {
        _elements.TryLevelUp(type);
    }

    public void HandleElementSkillAction()
    {
        _elements.CastSkill(_mercenary.elementSkillSet);
    }

    // PlayerInput Send Messages
    public void OnMove(InputValue value)
    {
        if (_deps.env.state.IsRunning() == false)
        {
            return;
        }

        ApplyMoveInput(value.Get<Vector2>());
    }

    // PlayerInput Send Messages
    public void OnDash(InputValue value)
    {
        _dash.TryDash();
    }

    #endregion

    protected override void OnBodyTriggerEnter(Body other)
    {
        if (other.actor is ICollectableDropItem collectableDropItem)
        {
            collectableDropItem.OnCollectedByPlayer(this);
        }
    }

    protected override void OnStateChanged(ActorState state)
    {
        if (state == ActorState.Dash)
        {
            var result = _dash.Dash(transform, _inputSource.LookDirection, () =>
            {
                if (_state.HasState(ActorState.Die))
                {
                    return;
                }

                _view.SetCollider(true);
                _state.SetState(_inputSource.MoveDirection == Vector2.zero ? ActorState.Idle : ActorState.Move);
            });
            if (result == true)
            {
                _view.SetCollider(false);
                _view.GetView<ActorDashView>().PlayDashEffect(_inputSource.LookDirection, _dash.speed);
            }
        }
        else if (state == ActorState.Die)
        {
            Die();
        }
    }
}
