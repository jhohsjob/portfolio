using System;
using UnityEngine;


public class UIElementSkillPresenter : IDisposable
{
    private readonly UIElementSkill _view;
    private readonly ElementCatalog _catalog;
    private readonly Action _onSkillAction;

    public UIElementSkillPresenter(UIElementSkill view, ElementCatalog catalog, Action onSkillAction)
    {
        _view = view;
        _catalog = catalog;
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

        var definition = _catalog.GetSkill(request.mask);

        _view.SetPreview(
            definition != null,
            ElementPalette.GetMixed(request.mask),
            definition != null ? LocalizationHelper.GetSynergyString(definition.GetNameKey()) : string.Empty);
    }
}