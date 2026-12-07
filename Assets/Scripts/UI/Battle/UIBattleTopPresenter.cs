using System;
using System.Collections.Generic;


public class UIBattleTopPresenter
{
    public class Deps
    {
        public IPopupService popupService;
        public ISceneService sceneService;
        public IBattleState battleState;
        public BattleRewardRuntime battleReward;
        public Action<ElementType> onElementUpgrade;
    }


    private readonly UIBattleTop _view;
    private readonly Deps _deps;

    private readonly List<ElementSynergyDefinition> _activeSynergies = new();
    private readonly List<string> _nameBuffer = new();

    public UIBattleTopPresenter(UIBattleTop view, Deps deps)
    {
        _view = view;
        _deps = deps;

        Bind();
    }

    public void Dispose()
    {
        Unbind();
    }

    private void Bind()
    {
        _view.onClickPause += OnClickPause;

        _deps.battleReward.onGoldChanged += OnGoldChanged;

        _view.onClickElementUpgrade += _deps.onElementUpgrade;

        EventHelper.AddEventListener(EventName.AddElement, OnAddElement);
        EventHelper.AddEventListener(EventName.SynergyActivated, OnSynergyActivated);
    }

    private void Unbind()
    {
        _view.onClickPause -= OnClickPause;

        _deps.battleReward.onGoldChanged -= OnGoldChanged;
        
        _view.onClickElementUpgrade -= _deps.onElementUpgrade;

        EventHelper.RemoveEventListener(EventName.AddElement, OnAddElement);
        EventHelper.RemoveEventListener(EventName.SynergyActivated, OnSynergyActivated);
    }

    public void Initialize()
    {
        _view.Initialize();
    }

    private void OnClickPause()
    {
        _deps.battleState.SetStatus(BattleStatus.Paused);

        var popupData = new UIPausePopupData(OnBattleResume, _deps.sceneService);
        _deps.popupService.ShowPopup<UIPausePopup>(
            address: PopupName.UIPausePopup,
            data: popupData,
            onLoadedCallback: popup =>
            {
                var presenter = new UIPausePopupPresenter(popup, popupData);
                popup.onDestroyAction = () =>
                {
                    presenter?.Dispose();
                    presenter = null;
                };
            });
    }

    private void OnBattleResume()
    {
        _deps.battleState.SetStatus(BattleStatus.Running);
    }

    private void OnGoldChanged(int gold)
    {
        _view.SetGold(gold);
    }

    private void OnAddElement(object sender, object data)
    {
        if (data is not IReadOnlyDictionary<ElementType, ElementProgress> elements)
        {
            return;
        }

        foreach (var element in elements)
        {
            _view.SetElement(element.Key, element.Value);
        }
    }

    private void RefreshActiveSynergies()
    {
        _nameBuffer.Clear();
        foreach (var synergy in _activeSynergies)
        {
            _nameBuffer.Add(LocalizationHelper.GetSynergyString(synergy.GetNameKey()));
        }

        _view.SetActiveSynergies(_nameBuffer);
    }

    private void OnSynergyActivated(object sender, object data)
    {
        if (data is not ElementSynergyDefinition synergy)
        {
            return;
        }

        if (_activeSynergies.Contains(synergy) == false)
        {
            _activeSynergies.Add(synergy);
        }

        _view.ShowSynergy(LocalizationHelper.GetSynergyString(synergy.GetNameKey()));
        RefreshActiveSynergies();
    }
}