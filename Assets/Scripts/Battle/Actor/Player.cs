using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class Player : Actor<Mercenary>, IElementEffectTarget
{
    public class Deps
    {
        public IAssetService assetService;
        public ElementCatalog elementCatalog;
        public IBattleEnvironment env;
    }


    private Deps _deps;

    private ElementCollector _element;
    public ElementCollector element => _element;

    private DashAbility _dash;
    public DashAbility dash => _dash;
    private SkillSelector _skill;

    private ElementSynergySystem _synergy;
    private readonly List<ElementSynergyDefinition> _newSynergies = new();
    private readonly List<Enemy> _burstBuffer = new();

    private float _hpRegen;
    private float _regenTimer;
    private int _dashTrailProjectileId;

    private IInputSource _inputSource;
    public IInputSource inputSource => _inputSource;

    public override float moveSpeed => stat.utility.moveSpeed + _additionalMoveSpeed;

    private float _additionalMoveSpeed;

    public event Action<int> onGoldCollected;

    protected override void Awake()
    {
        base.Awake();

        team = Team.Player;

        _element = new ElementCollector();
        _dash = new DashAbility();
        _skill = new SkillSelector();
        _synergy = new ElementSynergySystem();
        _inputSource = new PlayerInputSource();

        var dashView = gameObject.AddComponent<ActorDashView>();
        _view.AddView(dashView);
    }

    private void OnDestroy()
    {
        _element.onLevelup -= OnElementLevelUp;

#if DEBUG_MODE
        EventHelper.RemoveEventListener(EventName.DebugAddElement, OnDebugAddElement);
#endif
    }

    protected override void Update()
    {
        _dash?.Update(Time.deltaTime);
        UpdateRegen(Time.deltaTime);

        _inputSource?.UpdateInput();

        base.Update();
    }

    private void UpdateRegen(float deltaTime)
    {
        if (_hpRegen <= 0f || _state.HasState(ActorState.Die) || _deps.env.state.IsRunning() == false)
        {
            return;
        }

        _regenTimer += deltaTime;
        if (_regenTimer >= 1f)
        {
            _regenTimer -= 1f;
            _hpState.Recovery(_hpRegen);
        }
    }

    public void InitDependencies(Deps deps)
    {
        _deps = deps;
        _dash.InitDependencies(this);
    }

    public override void Init(Mercenary role)
    {
        base.Init(role);

        _deps.assetService.LoadMaterial("DashMat", mat =>
        {
            var dashView = _view.GetView<ActorDashView>();
            dashView.SetMaterial(mat);
        });

        CreateSkill(role.skillDataList);

        _element.Init(_deps.elementCatalog);
        _synergy.Init(_deps.elementCatalog.synergies);
        _dash.Init(role.dashSpeed, role.dashCount, role.dashCooldown);
    }

    protected override void Die()
    {
        _view.DeadAnimation();

        base.Die();
    }

    protected override void Bind()
    {
        base.Bind();

        _element.onLevelup += OnElementLevelUp;

#if DEBUG_MODE
        EventHelper.AddEventListener(EventName.DebugAddElement, OnDebugAddElement);
#endif
    }

    protected override void Unbind()
    {
        base.Unbind();

        _element.onLevelup -= OnElementLevelUp;

#if DEBUG_MODE
        EventHelper.RemoveEventListener(EventName.DebugAddElement, OnDebugAddElement);
#endif
    }

    private void CreateSkill(List<SkillData> skillDataList)
    {
        List<Skill> skills = new();

        foreach (var skillData in skillDataList)
        {
            var skill = (new GameObject(skillData.name)).AddComponent(skillData.behaviourType) as Skill;
            skill.transform.SetParent(transform, false);
            skill.Init(this, skillData, _deps.env);

            skills.Add(skill);
        }

        _skill.Init(skills);
    }

    public void AddGold(int gold)
    {
        onGoldCollected?.Invoke(gold);
    }

    public void HandleJoystickAction(Vector2 value)
    {
        if (_inputSource is PlayerInputSource input)
        {
            input.OnMove(value);
        }

        _state.SetState(_inputSource.MoveDirection == Vector2.zero ? ActorState.Idle : ActorState.Move);
    }

    public void HandleDashAction()
    {
        _dash.TryDash();
    }

    // PlayerInput Send Messages
    public void OnMove(InputValue value)
    {
        if (_deps.env.state.IsRunning() == false)
        {
            return;
        }

        if (_inputSource is PlayerInputSource input)
        {
            input.OnMove(value.Get<Vector2>());
        }

        _state.SetState(_inputSource.MoveDirection == Vector2.zero ? ActorState.Idle : ActorState.Move);
    }

    // PlayerInput Send Messages
    public void OnDash(InputValue value)
    {
        _dash.TryDash();
    }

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
            Vector3 startPos = transform.position;

            var result = _dash.Dash(transform, _inputSource.LookDirection, () =>
            {
                _view.SetCollider(true);
                _state.SetState(_inputSource.MoveDirection == Vector2.zero ? ActorState.Idle : ActorState.Move);
            });
            if (result == true)
            {
                _view.SetCollider(false);
                _view.GetView<ActorDashView>().PlayDashEffect(_inputSource.LookDirection, _dash.speed);
                SpawnDashTrail(startPos);
            }
        }
        else if (state == ActorState.Die)
        {
            Die();
        }
    }

    private void OnElementLevelUp(ElementType type, int level)
    {
        ApplyEffects(_deps.elementCatalog.GetByType(type)?.GetLevel(level)?.effects);

        _synergy.Evaluate(_element.GetLevel, _newSynergies);
        foreach (var synergy in _newSynergies)
        {
            ApplyEffects(synergy.effects);
            EventHelper.Send(EventName.SynergyActivated, this, synergy);
        }
    }

#if DEBUG_MODE
    private void OnDebugAddElement(object sender, object data)
    {
        if (data is not DebugElementRequest request ||
            _state.HasState(ActorState.Die) ||
            _deps.env.state.IsRunning() == false)
        {
            return;
        }

        if (request.fillLevel == false)
        {
            _element.AddElement(request.type);
            return;
        }

        var progress = _element.GetProgress(request.type);
        if (progress.isMax)
        {
            return;
        }

        // 현재 레벨이 올라갈 때까지 부족한 개수만큼 추가
        int remain = progress.required - progress.count;
        for (int i = 0; i < remain; i++)
        {
            _element.AddElement(request.type);
        }
    }
#endif

    private void ApplyEffects(ElementEffectDefinition[] effects)
    {
        if (effects == null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            if (effect != null)
            {
                effect.Apply(this);
            }
        }
    }
    public void HandleElementUpgradeAction(ElementType type)
    {
        if (CanAct() == false)
        {
            return;
        }

        _element.TryLevelUp(type);
    }

    public void HandleElementSkillAction()
    {
        if (CanAct() == false)
        {
            return;
        }

        var request = _element.PeekSkill();
        if (request.isValid == false)
        {
            return;
        }

        var definition = _deps.elementCatalog.GetSkill(request.mask);
        if (definition == null)
        {
            return;     // 정의가 없는 조합은 스톡을 소모하지 않는다
        }

        _element.ConsumeSkill(request);
        CastElementSkill(definition, request.amount, request.amount);
    }

    private bool CanAct()
    {
        return _state.HasState(ActorState.Die) == false && _deps.env.state.IsRunning();
    }

    private void CastElementSkill(ElementSkillDefinition definition, int amount, int mask)
    {
        ApplyEffects(definition.effects);

        if (definition.hasBurst == false)
        {
            return;
        }

        float radius = definition.GetRadius(amount);
        Vector3 origin = transform.position;

        _deps.env.GetEnemiesInRadius(origin, radius, _burstBuffer);

        float multiplier = definition.damageMultiplier * definition.GetDamageScale(amount);
        foreach (var enemy in _burstBuffer)
        {
            if (enemy == null || enemy.state.HasState(ActorState.Die))
            {
                continue;     // 앞선 피해로 연쇄 사망한 경우 방어
            }

            var request = new DamageRequest(stat, enemy.stat, multiplier);
            enemy.BeHit(DamageCalculator.Calculate(request).damage);
        }

        ElementBurstView.Play(origin, radius, ElementPalette.GetMixed(mask));
    }

    #region IElementEffectTarget

    public void AddMoveSpeed(float value) => _additionalMoveSpeed += value;
    public void AddDashDistance(float value) => _dash.AddDistance(value);
    public void AddDashCount(int value) => _dash.AddMaxCount(value);
    public void AddMaxHp(float value) => _hpState.AddMaxHp(value);
    public void AddAttack(float value) => stat.offensive.attack += value;
    public void UpgradeSkill(int steps) => _skill.Upgrade(steps);
    public void AddHpRegen(float perSecond) => _hpRegen += perSecond;
    public void EnableDashTrail(int projectileId)
    {
        var role = _deps.env.GetProjectile(projectileId);
        if (role == null)
        {
            return;
        }

        _deps.env.spawner.InitPool(role);   // 풀이 없으면 Spawn이 실패하므로 먼저 준비
        _dashTrailProjectileId = projectileId;
    }
    public void Heal(float amount) => _hpState.Recovery(amount);
    public void RefillDash() => _dash.Refill();

    private void SpawnDashTrail(Vector3 position)
    {
        if (_dashTrailProjectileId == 0)
        {
            return;
        }

        var role = _deps.env.GetProjectile(_dashTrailProjectileId);
        var zone = _deps.env.spawner.Spawn<ActorProjectile, ProjectileDefinition>(role, position);
        zone?.Shot(this);
    }

    #endregion
}