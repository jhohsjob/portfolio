#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


/// <summary>
/// 부팅/서버/저장 없이 전투만 실행하는 에디터 전용 진입점.
/// 유저와 스테이지는 가짜로 만들고, 몬스터/투사체/드롭은 선택한 에셋의 참조를 따라 자동 수집한다.
/// </summary>
public class BattleSandbox : MonoBehaviour
{
    public BattleScene battleScene;

    [Header("용병")]
    public MercenaryDefinition mercenary;
    [Min(1)]
    public int mercenaryLevel = 1;

    [Header("가짜 스테이지")]
    public Transform map;
    [Tooltip("level 값이 서로 달라야 한다")]
    public List<MapLevelDefinition> mapLevels = new();
    [Tooltip("0이면 처치 수로는 끝나지 않는다")]
    [Min(0)]
    public int killCount = 0;

    [Header("속성")]
    public List<ElementDefinition> elements = new();
    public List<ElementSynergyDefinition> synergies = new();

    private AssetService _assetService;
    private PopupService _popupService;

    private void Start()
    {
        Time.timeScale = 1f;

        if (battleScene == null || mercenary == null || map == null || mapLevels.Count == 0)
        {
            Debug.LogError("[BattleSandbox] battleScene, mercenary, map, mapLevels를 지정하세요.", this);
            return;
        }

        if (mercenary.skillTreeDefinition == null)
        {
            Debug.LogError($"[BattleSandbox] '{mercenary.name}' 용병에 Skill Tree Definition이 없습니다. 다른 용병을 지정하세요.", mercenary);
            return;
        }

        _assetService = new AssetService();
        _popupService = new PopupService(new PopupService.Deps
        {
            assetService = _assetService,
            soundService = new SilentSoundService(),
            container = CreatePopupCanvas(),
        });

        var factory = new RoleFactory();
        var mercenaries = new MercenaryCatalog(factory);
        var monsters = new MonsterCatalog(factory);
        var projectiles = new ProjectileCatalog(factory);
        var dropItems = new DropItemCatalog(factory);
        var elementCatalog = new ElementCatalog();
        var stages = new StageCatalog();

        SetupCatalogs(mercenaries, monsters, projectiles, dropItems, elementCatalog);

        var stageDefinition = CreateStage();
        stages.Setup(new Dictionary<int, StageDefinition> { { stageDefinition.Id, stageDefinition } });

        mercenaries.ApplyPVO(new MercenaryPVO { id = mercenary.Id, isOwned = true, level = mercenaryLevel });

        battleScene.InitDependencies(new BattleScene.Deps
        {
            assetService = _assetService,
            user = new User(null),      // 전투에서는 SetStage(빈 메서드)만 호출한다
            monsterCatalog = monsters,
            projectileCatalog = projectiles,
            dropItemCatalog = dropItems,
            elementCatalog = elementCatalog,
            stageService = new StageService(stages),
            sceneService = new RestartSceneService(gameObject.scene.path, _popupService),
            popupService = _popupService,
            request = new BattleRequest(stages.GetById(stageDefinition.Id), mercenaries.GetById(mercenary.Id)),
        });
        battleScene.Initialize();
    }

    private void OnDestroy()
    {
        _popupService?.Dispose();
        _assetService?.Dispose();
    }

    private StageDefinition CreateStage()
    {
        var mapDefinition = ScriptableObject.CreateInstance<MapDefinition>();
        mapDefinition.map = map;
        mapDefinition.levelDefinitions = mapLevels;

        var condition = ScriptableObject.CreateInstance<KillEnemiesCondition>();
        condition.killCount = killCount > 0 ? killCount : int.MaxValue;

        var stage = ScriptableObject.CreateInstance<StageDefinition>();
        stage.Id = 1;
        stage.stageName = "Sandbox";
        stage.mapDefinition = mapDefinition;
        stage.stageClearCondition = condition;

        return stage;
    }

    private void SetupCatalogs(MercenaryCatalog mercenaries, MonsterCatalog monsters, ProjectileCatalog projectiles,
                               DropItemCatalog dropItems, ElementCatalog elementCatalog)
    {
        var monsterDic = new Dictionary<int, MonsterDefinition>();
        var dropDic = new Dictionary<int, DropItemDefinition>();
        var projectileDic = new Dictionary<int, ProjectileDefinition>();

        void AddSkill(SkillDefinition skill)
        {
            if (skill == null || skill.projectileData == null) return;

            foreach (var projectile in skill.projectileData)
            {
                if (projectile != null) projectileDic[projectile.Id] = projectile;
            }
        }

        void AddEffects(ElementEffectDefinition[] effects)
        {
            if (effects == null) return;

            foreach (var effect in effects)
            {
                if (effect is DashTrailEffect trail && trail.zone != null)
                {
                    projectileDic[trail.zone.Id] = trail.zone;
                }
            }
        }

        void AddMonster(MonsterDefinition monster)
        {
            if (monster == null) return;

            monsterDic[monster.Id] = monster;
            foreach (var slot in monster.skills)
            {
                AddSkill(slot?.skill);
            }
        }

        foreach (var level in mapLevels)
        {
            if (level.spawnDefinition != null)
            {
                foreach (var enemy in level.spawnDefinition.enemyEntries)
                {
                    AddMonster(enemy.monster);
                    foreach (var drop in enemy.dropItemEntries)
                    {
                        if (drop.dropItem != null) dropDic[drop.id] = drop.dropItem;
                    }
                }
            }

            foreach (var boss in level.bosses)
            {
                AddMonster(boss?.boss);
            }
        }

        foreach (var skill in mercenary.skillTreeDefinition.skillDefinitions)
        {
            AddSkill(skill);
        }

        var elementDic = new Dictionary<int, ElementDefinition>();
        foreach (var element in elements)
        {
            elementDic[element.Id] = element;
            foreach (var level in element.levels) AddEffects(level.effects);
        }

        var synergyDic = new Dictionary<int, ElementSynergyDefinition>();
        foreach (var synergy in synergies)
        {
            synergyDic[synergy.Id] = synergy;
            AddEffects(synergy.effects);
        }

        for (var set = mercenary.elementSkillSet; set != null; set = set.baseSet)
        {
            foreach (var skill in set.skills)
            {
                if (skill == null) continue;

                AddEffects(skill.commonEffects);
                foreach (var tier in skill.tiers) AddEffects(tier.effects);
            }
        }

        mercenaries.Setup(new Dictionary<int, MercenaryDefinition> { { mercenary.Id, mercenary } });
        monsters.Setup(monsterDic);
        projectiles.Setup(projectileDic);
        dropItems.Setup(dropDic);
        elementCatalog.Setup(elementDic);
        elementCatalog.SetupSynergies(synergyDic);
    }

    private Transform CreatePopupCanvas()
    {
        var root = new GameObject("SandboxPopupCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        var alpha = new GameObject("AlphaBlack", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)alpha.transform;
        rect.SetParent(root.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        alpha.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);
        alpha.SetActive(false);

        return root.transform;
    }

    // 로비로 나가는 요청은 테스트 씬 재시작으로 처리한다
    private sealed class RestartSceneService : ISceneService
    {
        private readonly string _path;
        private readonly IPopupService _popupService;

        public RestartSceneService(string path, IPopupService popupService)
        {
            _path = path;
            _popupService = popupService;
        }

        public void LoadBootScene() => Restart();
        public void LoadLobbyScene() => Restart();
        public void LoadBattleScene(BattleRequest request) => Restart();
        public void Dispose() { }

        private void Restart()
        {
            _popupService.CloseAllPopup();
            Time.timeScale = 1f;
            EditorSceneManager.LoadSceneInPlayMode(_path, new LoadSceneParameters(LoadSceneMode.Single));
        }
    }

    private sealed class SilentSoundService : ISoundService
    {
        public void Initialize(SoundRoot soundRoot) { }
        public void SetupDefinition(Dictionary<int, SoundDefinition> soundDatas) { }
        public void PlayBGM(int id) { }
        public void PlaySFX(int id) { }
        public void StopBGM() { }
        public void SetBGMVolume(float volume) { }
        public void SetSFXVolume(float volume) { }
        public void SetMute(bool mute) { }
    }
}
#endif
