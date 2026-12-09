using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 플레이어의 속성 수집 / 레벨업 / 시너지 / 속성 스킬 시전을 담당한다.
/// </summary>
public class PlayerElementController
{
    public sealed class Deps
    {
        public ElementCatalog elementCatalog;
        public IBattleEnvironment env;
        public IElementEffectTarget effectTarget;
        public ActorStat stat;          // 공격자 스탯 (버스트 피해 계산용)
        public Transform owner;         // 시전 위치
        public Func<bool> canAct;       // 생존 + 전투 진행 중 여부
    }


    private readonly Deps _deps;

    private readonly ElementCollector _collector = new();
    private readonly ElementSynergySystem _synergy = new();
    private readonly List<ElementSynergyDefinition> _newSynergies = new();
    private readonly List<Enemy> _burstBuffer = new();

    public ElementCollector collector => _collector;

    public PlayerElementController(Deps deps)
    {
        _deps = deps;
    }

    public void Init()
    {
        _collector.Init(_deps.elementCatalog);
        _synergy.Init(_deps.elementCatalog.synergies);
    }

    public void Bind()
    {
        _collector.onLevelup += OnElementLevelUp;

#if DEBUG_MODE
        EventHelper.AddEventListener(EventName.DebugAddElement, OnDebugAddElement);
#endif
    }

    public void Unbind()
    {
        _collector.onLevelup -= OnElementLevelUp;

#if DEBUG_MODE
        EventHelper.RemoveEventListener(EventName.DebugAddElement, OnDebugAddElement);
#endif
    }

    public void TryLevelUp(ElementType type)
    {
        if (_deps.canAct() == false)
        {
            return;
        }

        _collector.TryLevelUp(type);
    }

    public void CastSkill(ElementSkillSet set)
    {
        if (_deps.canAct() == false)
        {
            return;
        }

        var request = _collector.PeekSkill();
        if (request.isValid == false)
        {
            return;
        }

        var definition = set != null ? set.GetSkill(request.mask) : null;
        if (definition == null)
        {
            return;     // 세트가 없거나 정의 없는 조합은 스톡을 소모하지 않는다
        }

        _collector.ConsumeSkill(request);
        CastElementSkill(definition, request.amount, request.mask);
    }

    private void CastElementSkill(ElementSkillDefinition definition, int tier, int mask)
    {
        var tierData = definition.GetTier(tier);

        ApplyEffects(definition.commonEffects);
        ApplyEffects(tierData?.effects);

        if (tierData == null || tierData.damageMultiplier <= 0f)
        {
            return;
        }

        Vector3 origin = _deps.owner.position;
        _deps.env.GetEnemiesInRadius(origin, tierData.radius, _burstBuffer);

        foreach (var enemy in _burstBuffer)
        {
            if (enemy == null || enemy.state.HasState(ActorState.Die))
            {
                continue;     // 앞선 피해로 연쇄 사망한 경우 방어
            }

            var request = new DamageRequest(_deps.stat, enemy.stat, tierData.damageMultiplier);
            enemy.BeHit(DamageCalculator.Calculate(request).damage);
        }

        ElementBurstView.Play(origin, tierData.radius, ElementPalette.GetMixed(mask));
    }

    private void OnElementLevelUp(ElementType type, int level)
    {
        ApplyEffects(_deps.elementCatalog.GetByType(type)?.GetLevel(level)?.effects);

        _synergy.Evaluate(_collector.GetLevel, _newSynergies);
        foreach (var synergy in _newSynergies)
        {
            ApplyEffects(synergy.effects);
            EventHelper.Send(EventName.SynergyActivated, this, synergy);
        }
    }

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
                effect.Apply(_deps.effectTarget);
            }
        }
    }

#if DEBUG_MODE
    private void OnDebugAddElement(object sender, object data)
    {
        if (data is not DebugElementRequest request || _deps.canAct() == false)
        {
            return;
        }

        if (request.fillLevel == false)
        {
            _collector.AddElement(request.type);
            return;
        }

        var progress = _collector.GetProgress(request.type);
        if (progress.isMax)
        {
            return;
        }

        // 현재 레벨이 올라갈 때까지 부족한 개수만큼 추가
        int remain = progress.required - progress.count;
        for (int i = 0; i < remain; i++)
        {
            _collector.AddElement(request.type);
        }
    }
#endif
}