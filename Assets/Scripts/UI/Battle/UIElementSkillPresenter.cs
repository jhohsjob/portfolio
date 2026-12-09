using System;
using UnityEngine;


public class UIElementSkillPresenter : IDisposable
{
    private readonly UIElementSkill _view;
    private readonly ElementSkillSet _skillSet;
    private readonly Action _onSkillAction;

    public UIElementSkillPresenter(UIElementSkill view, ElementSkillSet skillSet, Action onSkillAction)
    {
        _view = view;
        _skillSet = skillSet;
        _onSkillAction = onSkillAction;

        _view.onClick += HandleClick;
        EventHelper.AddEventListener(EventName.ElementSkillPreview, OnPreview);
    }

    public void Dispose()
    {
        _view.onClick -= HandleClick;
        EventHelper.RemoveEventListener(EventName.ElementSkillPreview, OnPreview);
    }

    public void Initialize()
    {
        _view.SetPreview(false, Color.gray, string.Empty);
    }

    private void HandleClick()
    {
        _onSkillAction?.Invoke();
    }

    private void OnPreview(object sender, object data)
    {
        if (data is not ElementSkillRequest request || request.isValid == false)
        {
            _view.SetPreview(false, Color.gray, string.Empty);
            return;
        }

        var definition = _skillSet != null ? _skillSet.GetSkill(request.mask) : null;

        _view.SetPreview(
            definition != null,
            ElementPalette.GetMixed(request.mask),
            definition != null ? $"{LocalizationHelper.GetElementSkillString(definition.GetNameKey())} Lv.{request.tier}" : string.Empty);
    }
}