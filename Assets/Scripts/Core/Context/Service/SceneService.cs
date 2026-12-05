using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;


public interface ISceneService
{
    void LoadBootScene();
    void LoadLobbyScene();
    void LoadBattleScene(BattleRequest request);
    void Dispose();
}

public static class SceneNames
{
    public const string Boot = "01.BootScene";
    public const string Lobby = "02.LobbyScene";
    public const string Battle = "03.BattleScene";
}

public class SceneService : ISceneService, IDisposable
{
    public sealed class Deps
    {
        public IAssetService assetService;
        public ILocaleService localeService;
        public ISoundService soundService;
        public IDeviceSettings deviceSettings;
        public User user;
        public ICurrencyService currencyService;
        public MercenaryCatalog mercenaryCatalog;
        public GachaCatalog gachaCatalog;
        public StageCatalog stageCatalog;
        public MercenaryService mercenaryService;
        public PurchaseService purchaseService;
        public GachaService gachaService;
        public StageService stageService;
        public ElementCatalog elementCatalog;
        public IPopupService popupService;

        public MonsterCatalog monsterCatalog;
        public ProjectileCatalog projectileCatalog;
        public DropItemCatalog dropItemCatalog;
    }


    private BattleRequest _battleRequest;

    private Deps _deps;

    private readonly CancellationTokenSource _cts = new();

    private bool _isLoading;
    private bool _disposed;

    public SceneService(Deps deps)
    {
        _deps = deps;
    }

    public void LoadBootScene() => TransitionAsync(SceneNames.Boot, inject: null, bgm: null).Forget();

    public void LoadLobbyScene() => TransitionAsync(SceneNames.Lobby, InjectLobbyScene, SoundId.BGM_LOBBY).Forget();

    public void LoadBattleScene(BattleRequest request)
    {
        _battleRequest = request;
        TransitionAsync(SceneNames.Battle, InjectBattleScene, SoundId.BGM_BATTLE).Forget();
    }

    public void Dispose()
    {
        if (_disposed == true)
        {
            return;
        }
        _disposed = true;

        _cts.Cancel();
        _cts.Dispose();
    }

    private async UniTask TransitionAsync(string sceneName, Action inject, int? bgm)
    {
        if (_disposed == true)
        {
            return;
        }

        if (_isLoading == true)
        {
            Debug.LogWarning($"Scene transition already in progress. Ignored: {sceneName}");
            return;
        }

        _isLoading = true;
        var ct = _cts.Token;

        try
        {
            _deps.soundService.StopBGM();
            await UniTask.Yield(ct);

            _deps.popupService.CloseAllPopup();
            await UniTask.Yield(ct);

            var op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                throw new InvalidOperationException($"Failed to start loading scene '{sceneName}'");
            }

            await op.ToUniTask(cancellationToken: ct);

            ct.ThrowIfCancellationRequested();

            inject?.Invoke();

            if (bgm.HasValue)
            {
                _deps.soundService.PlayBGM(bgm.Value);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void InjectLobbyScene()
    {
        var lobbyScene = UnityEngine.Object.FindAnyObjectByType<LobbyScene>();
        if (lobbyScene == null)
        {
            Debug.LogError("LobbyScene not found");
            return;
        }

        lobbyScene.InitDependencies(new LobbyScene.Deps
        {
            assetService = _deps.assetService,
            localeService = _deps.localeService,
            soundService = _deps.soundService,
            deviceSettings = _deps.deviceSettings,
            user = _deps.user,
            currencyService = _deps.currencyService,
            mercenaryCatalog = _deps.mercenaryCatalog,
            gachaCatalog = _deps.gachaCatalog,
            stageCatalog = _deps.stageCatalog,
            mercenaryService = _deps.mercenaryService,
            purchaseService = _deps.purchaseService,
            gachaService = _deps.gachaService,
            stageService = _deps.stageService,
            sceneService = this,
            popupService = _deps.popupService,

        });
        lobbyScene.Initialize();
    }

    private void InjectBattleScene()
    {
        var battleScene = UnityEngine.Object.FindAnyObjectByType<BattleScene>();
        if (battleScene == null)
        {
            Debug.LogError("BattleScene not found");
            return;
        }

        battleScene.InitDependencies(new BattleScene.Deps
        {
            assetService = _deps.assetService,
            user = _deps.user,
            monsterCatalog = _deps.monsterCatalog,
            projectileCatalog = _deps.projectileCatalog,
            dropItemCatalog = _deps.dropItemCatalog,
            elementCatalog = _deps.elementCatalog,
            stageService = _deps.stageService,
            sceneService = this,
            popupService = _deps.popupService,

            request = _battleRequest,
        });
        battleScene.Initialize();
    }
}