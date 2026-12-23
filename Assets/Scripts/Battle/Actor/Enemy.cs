using System;
using System.Collections.Generic;
using UnityEngine;


public class Enemy : Actor<Monster>
{
    private const float AttackInterval = 0.5f;

    private ElementMarkerView _marker;

    private Vector3 _diePos = Vector3.zero;
    public Vector3 diePos => _diePos;

    private float _damage = 1f;

    private Monster _monster;
    public MonsterGrade grade => _monster != null ? _monster.grade : MonsterGrade.Normal;
    private IBattleEnvironment _env;
    private SkillController _skills;
    private bool _skillsBuilt;

    /// <summary> 체력이 변할 때 (보스 체력바 등). 사망 시 정리된다 </summary>
    public event Action<ChangeHpData> onHpChanged;
    public event Action<Enemy> onDeath;

    private Player _contactPlayer;
    private float _attackCooldown;

    protected override void Awake()
    {
        base.Awake();

        team = Team.Enemy;
        _marker = _view.AddView<ElementMarkerView>();
    }

    public override void Init(Monster role)
    {
        base.Init(role);

        _monster = role;
    }

    /// <summary>
    /// 스폰마다 호출. 스킬은 풀에서 생성될 때는 전투 환경이 아직 없으므로 첫 스폰에서 만든다.
    /// </summary>
    public void SetupSkills(IBattleEnvironment env, Transform target)
    {
        if (env == null || _monster == null)
        {
            return;
        }

        _env = env;

        if (_skillsBuilt == false)
        {
            _skillsBuilt = true;
            _skills = BuildSkills(env);
        }

        _skills?.Restart(target);
    }

    private SkillController BuildSkills(IBattleEnvironment env)
    {
        var skills = new List<Skill>();
        var slots = new List<MonsterSkillSlot>();

        foreach (var slot in _monster.skillSlots)
        {
            if (slot == null || slot.skill == null)
            {
                continue;
            }

            if (slot.maxHpRatio > 0f && slot.minHpRatio > slot.maxHpRatio)
            {
                Debug.LogWarning($"[{name}] '{slot.skill.name}' 슬롯의 체력 구간({slot.minHpRatio}~{slot.maxHpRatio})이 잘못되어 사용되지 않습니다.");
            }

            var data = new SkillData(slot.skill);
            var skill = SkillFactory.Create(data.behaviourType, slot.skill.name);
            skill.Init(this, data, env);

            skills.Add(skill);
            slots.Add(slot);
        }

        if (skills.Count == 0)
        {
            return null;
        }

        var controller = new SkillController(new WeightedSkillPolicy(slots, GetHpRatio), CanUseSkill);
        controller.Init(skills);

        return controller;
    }

    private bool CanUseSkill()
    {
        return _env != null && _state.HasState(ActorState.Move) && _env.state.IsRunning();
    }

    private float GetHpRatio()
    {
        var data = _hpState.GetCurrentData();
        return data.maxHp > 0f ? data.fillAmount : 1f;
    }

    protected override void Update()
    {
        UpdateContactAttack();

#if DEBUG_MODE
        if (DebugBattleInput.debugEnemyPause == true)
        {
            return;
        }
#endif

        if (_skills != null)
        {
            _skills.Update(Time.deltaTime);

            if (_skills.blocksMove == true)
            {
                return;
            }
        }

        base.Update();
    }

    public override void Enter(int id, int sortingOrder, Action<ActorBase> onDied)
    {
        // 풀 재사용 대비
        _contactPlayer = null;
        _attackCooldown = 0f;

        base.Enter(id, sortingOrder, onDied);

        _state.SetState(ActorState.Move);
    }

    public ChangeHpData GetHpData()
    {
        return _hpState.GetCurrentData();
    }

    // Actor.OnHpChanged는 체력이 0이면 Die()까지 호출하므로, 알림을 base보다 먼저 보낸다
    public override void OnHpChanged(ChangeHpData data)
    {
        onHpChanged?.Invoke(data);

        base.OnHpChanged(data);
    }

    protected override void Die()
    {
        onDeath?.Invoke(this);
        onDeath = null;
        onHpChanged = null;

        _diePos = transform.localPosition;

        _contactPlayer = null;
        _skills?.Clear();

        _marker.Hide();

        base.Die();
    }

    public void SetElementMark(ElementType type)
    {
        _marker.Show(type, sizeMultiplier: 1.3f);
    }

    protected override void OnBodyTriggerEnter(Body other)
    {
        if (other.actor is Player player)
        {
            _contactPlayer = player;
            TryContactAttack();
        }
    }

    protected override void OnBodyTriggerExit(Body other)
    {
        if (other.actor == _contactPlayer)
        {
            _contactPlayer = null;
        }
    }

    private void UpdateContactAttack()
    {
        if (_attackCooldown > 0f)
        {
            _attackCooldown -= Time.deltaTime;
        }

        TryContactAttack();
    }

    private void TryContactAttack()
    {
        if (_contactPlayer == null || _attackCooldown > 0f)
        {
            return;
        }

        // 사망한 액터는 상태가 Clear되어 None이 된다
        if (_contactPlayer.state.current is ActorState.None or ActorState.Die)
        {
            _contactPlayer = null;
            return;
        }

        _attackCooldown = AttackInterval;

        DamageResult result = CalculateDamage(_contactPlayer);
        _contactPlayer.BeHit(result.damage);
    }

    private DamageResult CalculateDamage(ActorBase target)
    {
        DamageRequest request = new DamageRequest(stat, target.stat, 1f);

        return DamageCalculator.Calculate(request);
    }
}
