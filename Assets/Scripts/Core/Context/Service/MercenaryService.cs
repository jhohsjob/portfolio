using System;
using System.Collections.Generic;
using System.Threading.Tasks;


public class MercenaryService : IDisposable
{
    public class Deps
    {
        public MercenaryCatalog catalog;
        public IGameServer gameServer;
        public User user;
        public ICurrencyService currencyService;
    }


    private MercenaryCatalog _catalog;
    private IGameServer _gameServer;
    private User _user;
    private ICurrencyService _currencyService;

    private MercenaryLevelSystem _levelSystem = new();
    private MercenaryGradeSystem _gradeSystem = new();

    public MercenaryService(Deps deps)
    {
        _catalog = deps.catalog;
        _gameServer = deps.gameServer;
        _user = deps.user;
        _currencyService = deps.currencyService;

        Bind();
    }

    public void Dispose()
    {
        Unbind();
    }

    private void Bind()
    {
    }

    private void Unbind()
    {
    }

    public void SetupLevels(List<MercenaryLevelData> mercenaryLevels)
    {
        _levelSystem.Setup(mercenaryLevels);
    }

    public void SetupGrades(List<MercenaryGradeData> mercenaryGrades)
    {
        _gradeSystem.Setup(mercenaryGrades);
    }

    public int GetAvailableMaxLevel(int level, int userLevel, int gold)
    {
        return _levelSystem.GetAvailableMaxLevel(level, userLevel, gold);
    }

    public async Task<ResultCode> LevelUp(int id, int targetLevel)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return ResultCode.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return ResultCode.NotOwned;
        }

        var check = _levelSystem.CheckLevelUp(mercenary.level, targetLevel, _user.level, _currencyService.Get(CurrencyType.Gold));
        if (check != ResultCode.Success)
        {
            return check;
        }

        MercenaryLevelUpRequest request = new MercenaryLevelUpRequest
        {
            mercenaryId = id,
            targetLevel = targetLevel
        };

        var response = await _gameServer.MercenaryLevelUpAsync(request);

        if (response.result == ResultCode.Success)
        {
            _catalog.ApplyPVO(response.mercenary);

            _user.ApplyPVO(response.user);
        }

        return response.result;
    }

    public async Task<ResultCode> LevelReset(int id)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return ResultCode.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return ResultCode.NotOwned;
        }

        MercenaryLevelResetRequest request = new MercenaryLevelResetRequest
        {
            mercenaryId = id
        };

        var response = await _gameServer.MercenaryLevelResetAsync(request);

        if (response.result == ResultCode.Success)
        {
            _catalog.ApplyPVO(response.mercenary);

            _user.ApplyPVO(response.user);
        }

        return response.result;
    }

    public bool CanGradeUp(int grade, int targetGrade, int shardCount)
    {
        return _gradeSystem.CheckGradeUp(grade, targetGrade, shardCount) == ResultCode.Success;
    }

    public int GetGradeUpCost(int grade, int targetGrade)
    {
        return _gradeSystem.GetGradeUpCost(grade, targetGrade);
    }

    public (int current, int required) GetGradeUpProgress(int grade, int shardCount)
    {
        return _gradeSystem.GetGradeUpProgress(grade, shardCount);
    }

    public async Task<ResultCode> GradeUp(int id)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return ResultCode.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return ResultCode.NotOwned;
        }

        MercenaryGradeUpRequest request = new MercenaryGradeUpRequest
        {
            mercenaryId = id,
            targetGrade = mercenary.grade + 1
        };

        var response = await _gameServer.MercenaryGradeUpAsync(request);

        if (response.result == ResultCode.Success)
        {
            _catalog.ApplyPVO(response.mercenary);
        }

        return response.result;
    }

#if DEBUG_MODE
    public async Task DebugUnlockAll() => ApplyAll(await _gameServer.DebugUnlockAllMercenariesAsync());

    public async Task DebugAddShard(int amount) => ApplyAll(await _gameServer.DebugAddShardAsync(amount));

    private void ApplyAll(List<MercenaryPVO> pvos)
    {
        foreach (var pvo in pvos)
        {
            _catalog.ApplyPVO(pvo);
        }
    }
#endif
}
