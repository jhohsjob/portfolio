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

    public async Task<MercenaryLevelUpResult> LevelUp(int id, int targetLevel)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return MercenaryLevelUpResult.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return MercenaryLevelUpResult.NotOwned;
        }

        var check = _levelSystem.CheckLevelUp(mercenary.level, targetLevel, _user.level, _currencyService.Get(CurrencyType.Gold));
        if (check != MercenaryLevelUpResult.Success)
        {
            return check;
        }

        MercenaryLevelUpRequest request = new MercenaryLevelUpRequest
        {
            mercenaryId = id,
            targetLevel = targetLevel
        };

        var response = await _gameServer.MercenaryLevelUpAsync(request);

        if (response.result == NetworkResult.SUCCESS)
        {
            _catalog.ApplyPVO(response.mercenary);

            _user.ApplyPVO(response.user);

            return MercenaryLevelUpResult.Success;
        }

        return response.result switch
        {
            NetworkResult.E_MERCENARY_INVALID => MercenaryLevelUpResult.Invalid,
            NetworkResult.E_MERCENARY_INVALID_ID => MercenaryLevelUpResult.InvalidId,
            NetworkResult.E_MERCENARY_NOT_OWNED => MercenaryLevelUpResult.NotOwned,
            NetworkResult.E_MERCENARY_MAX_LEVEL => MercenaryLevelUpResult.MaxLevel,
            NetworkResult.E_MERCENARY_INVALID_LEVEL => MercenaryLevelUpResult.InvalidLevel,
            NetworkResult.E_MERCENARY_NOT_ENOUGH_GOLD => MercenaryLevelUpResult.NotEnoughGold,
            _ => MercenaryLevelUpResult.Invalid
        };
    }

    public async Task<MercenaryLevelResetResult> LevelReset(int id)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return MercenaryLevelResetResult.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return MercenaryLevelResetResult.NotOwned;
        }

        MercenaryLevelResetRequest request = new MercenaryLevelResetRequest
        {
            mercenaryId = id
        };

        var response = await _gameServer.MercenaryLevelResetAsync(request);

        if (response.result == NetworkResult.SUCCESS)
        {
            _catalog.ApplyPVO(response.mercenary);

            _user.ApplyPVO(response.user);

            return MercenaryLevelResetResult.Success;
        }

        return response.result switch
        {
            NetworkResult.E_MERCENARY_INVALID => MercenaryLevelResetResult.Invalid,
            NetworkResult.E_MERCENARY_INVALID_ID => MercenaryLevelResetResult.InvalidId,
            NetworkResult.E_MERCENARY_NOT_OWNED => MercenaryLevelResetResult.NotOwned,
            _ => MercenaryLevelResetResult.Invalid
        };
    }

    public bool CanGradeUp(int grade, int targetGrade, int shardCount)
    {
        return _gradeSystem.CheckGradeUp(grade, targetGrade, shardCount) == MercenaryGradeUpResult.Success;
    }

    public int GetGradeUpCost(int grade, int targetGrade)
    {
        return _gradeSystem.GetGradeUpCost(grade, targetGrade);
    }

    public (int current, int required) GetGradeUpProgress(int grade, int shardCount)
    {
        return _gradeSystem.GetGradeUpProgress(grade, shardCount);
    }

    public async Task<MercenaryGradeUpResult> GradeUp(int id)
    {
        var mercenary = _catalog.GetById(id);
        if (mercenary == null)
        {
            return MercenaryGradeUpResult.InvalidId;
        }

        if (mercenary.isOwned == false)
        {
            return MercenaryGradeUpResult.NotOwned;
        }

        MercenaryGradeUpRequest request = new MercenaryGradeUpRequest
        {
            mercenaryId = id,
            targetGrade = mercenary.grade + 1
        };

        var response = await _gameServer.MercenaryGradeUpAsync(request);

        if (response.result == NetworkResult.SUCCESS)
        {
            _catalog.ApplyPVO(response.mercenary);

            return MercenaryGradeUpResult.Success;
        }

        return response.result switch
        {
            NetworkResult.E_MERCENARY_INVALID => MercenaryGradeUpResult.Invalid,
            NetworkResult.E_MERCENARY_INVALID_ID => MercenaryGradeUpResult.InvalidId,
            NetworkResult.E_MERCENARY_NOT_OWNED => MercenaryGradeUpResult.NotOwned,
            NetworkResult.E_MERCENARY_MAX_GRADE => MercenaryGradeUpResult.MaxGrade,
            NetworkResult.E_MERCENARY_INVALID_GRADE => MercenaryGradeUpResult.InvalidGrade,
            NetworkResult.E_MERCENARY_NOT_ENOUGH_SHARD => MercenaryGradeUpResult.NotEnoughShard,
            _ => MercenaryGradeUpResult.Invalid
        };
    }
}
