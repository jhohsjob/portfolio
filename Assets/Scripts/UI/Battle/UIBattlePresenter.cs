using System;
using UnityEngine;


public class UIBattlePresenter : IDisposable
{
    public sealed class Deps
    {
        public IAssetService assetService;
        public ISceneService sceneLoader;
        public IPopupService popupService;
        public IBattleState battleState;
        public BattleRewardRuntime battleReward;
        public DashAbility dash;
        public Action onDashAction;
        public Action<Vector2> onJoystickAction;
        public Camera mainCamera;
        public ElementSkillSet elementSkillSet;
        public Action<ElementType> onElementUpgrade;
        public Action onElementSkill;
        public Func<bool> onToggleAuto;
    }


    private readonly UIBattle _view;
    private readonly Deps _deps;

    private UIBattleTopPresenter _topPresenter;
    private UIDashPresenter _dashPresenter;
    private UIElementSkillPresenter _elementSkillPresenter;
    private HpBarController _hpBarController;
    private UIBossHpBarPresenter _bossHpBarPresenter;

    public UIBattlePresenter(UIBattle view, Deps deps)
    {
        _view = view;
        _deps = deps;

        _topPresenter = new UIBattleTopPresenter(_view.topView, new UIBattleTopPresenter.Deps
        {
            popupService = deps.popupService,
            sceneService = deps.sceneLoader,
            battleState = deps.battleState,
            battleReward = deps.battleReward,
            onElementUpgrade = deps.onElementUpgrade,
        });

        _dashPresenter = new UIDashPresenter(_view.dashView, deps.dash, deps.onDashAction);

        _elementSkillPresenter = new UIElementSkillPresenter(view.elementSkillView, deps.elementSkillSet, deps.onElementSkill);

        _hpBarController = view.hpBarController;
        _hpBarController.InitDependencies(deps.mainCamera, deps.assetService);

        _bossHpBarPresenter = new UIBossHpBarPresenter(view.bossHpBarView);

        Bind();

        _view.PanelChange(UIBattle.PanelMode.Start);
    }

    public void Dispose()
    {
        _topPresenter?.Dispose();
        _dashPresenter?.Dispose();
        _elementSkillPresenter?.Dispose();
        _bossHpBarPresenter?.Dispose();

        Unbind();
    }

    private void Bind()
    {
        _view.onClickLobby += OnClickLobby;
        _view.onClickAuto += OnClickAuto;
        _view.joystickView.onJoystickMove += _deps.onJoystickAction;

        EventHelper.AddEventListener(EventName.BattleStatus, OnBattleStatus);
    }

    private void Unbind()
    {
        _view.onClickLobby -= OnClickLobby;
        _view.onClickAuto -= OnClickAuto;
        _view.joystickView.onJoystickMove -= _deps.onJoystickAction;

        EventHelper.RemoveEventListener(EventName.BattleStatus, OnBattleStatus);
    }

    public void Initialize()
    {
        _topPresenter.Initialize();
        _dashPresenter.Initialize();
        _elementSkillPresenter.Initialize();
        _hpBarController.Initialize();
    }

    private void OnClickLobby()
    {
        _deps.sceneLoader.LoadLobbyScene();
    }

    private void OnClickAuto()
    {
        _view.SetAuto(_deps.onToggleAuto());
    }

    private void OnBattleStatus(object sender, object data)
    {
        if (data is not BattleStatus status)
        {
            return;
        }

        switch (status)
        {
            case BattleStatus.Running:
                _view.StartDirectionAsync().Forget();
                break;

            case BattleStatus.Win:
                _view.BattleWinDirection();
                break;

            case BattleStatus.Lose:
                _view.BattleLoseDirection();
                break;
        }
    }
}
