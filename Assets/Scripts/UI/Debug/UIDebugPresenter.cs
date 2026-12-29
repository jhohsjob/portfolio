#if DEBUG_MODE
public class UIDebugPresenter
{
    public class Deps
    {
        public User user;
        public MercenaryService mercenaryService;
        public ISceneService sceneService;
    }


    private UIDebug _view;
    private Deps _deps;

    public UIDebugPresenter(UIDebug view)
    {
        _view = view;

        view.onClickAddUserExp += OnClickUserAddExp;
        view.onClickAddGold += OnClickAddGold;
        view.onClickAddGem += OnClickAddGem;
        view.onClickUnlockAll += OnClickUnlockAll;
        view.onClickAddShard += OnClickAddShard;
        view.onClickResetSave += OnClickResetSave;
    }

    public void Initialize(Deps deps)
    {
        _deps = deps;
    }

    private async void OnClickUserAddExp()
    {
        await _deps.user.DebugAddExp();
    }

    private async void OnClickAddGold()
    {
        await _deps.user.DebugAddGold();
    }

    private async void OnClickAddGem()
    {
        await _deps.user.DebugAddGem();
    }

    private async void OnClickUnlockAll()
    {
        await _deps.mercenaryService.DebugUnlockAll();
    }

    private async void OnClickAddShard()
    {
        await _deps.mercenaryService.DebugAddShard(10);
    }

    // 기기 설정(save.json)은 남기고 게임 진행 데이터만 지운 뒤 부트부터 다시 시작한다
    private void OnClickResetSave()
    {
        StoragePaths.Delete("user_save.json");
        StoragePaths.Delete("mercenary_save.json");
        StoragePaths.Delete("product_save.json");
        StoragePaths.Delete("gacha_save.json");

        _deps.sceneService.LoadBootScene();
    }
}
#endif
