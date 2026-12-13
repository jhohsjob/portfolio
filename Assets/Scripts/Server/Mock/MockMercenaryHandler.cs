using System.Threading.Tasks;


public class MockMercenaryHandler
{
    private readonly MockMercenaryDomain _mercenaryService;
    private readonly MockUserDomain _userService;

    public MockMercenaryHandler(MockMercenaryDomain mercenary, MockUserDomain user)
    {
        _mercenaryService = mercenary;
        _userService = user;
    }

    private MercenaryPVO SnapshotMercenary(int id)
    {
        return new MercenaryPVO(_mercenaryService.GetMercenaryPVOById(id));
    }

    public async Task<MercenaryAcquireResponse> MercenaryAcquireAsync(MercenaryAcquireRequest request)
    {
        MercenaryAcquireResponse response = new();

        var definition = _mercenaryService.GetMercenaryDefinitionById(request.mercenaryId);
        if (definition == null)
        {
            response.result = ResultCode.InvalidId;
            return response;
        }

        var pvo = _mercenaryService.GetMercenaryPVOById(request.mercenaryId);
        if (pvo == null)
        {
            response.result = ResultCode.Invalid;
            return response;
        }

        if (pvo.isOwned == true)
        {
            response.result = ResultCode.AlreadyOwned;
            return response;
        }

        switch (definition.acquire.type)
        {
            case MercenaryAcquireType.CurrencyGold:
                var gold = _userService.gold;
                if (gold < definition.acquire.value)
                {
                    response.result = ResultCode.NotEnoughGold;
                    return response;
                }

                await _mercenaryService.AcquireAsync(request.mercenaryId);

                await _userService.ChangeGold(-definition.acquire.value);

                response.mercenary = SnapshotMercenary(request.mercenaryId);
                response.user = _userService.GetUser();
                response.result = ResultCode.Success;
                break;

            default:
                response.result = ResultCode.Invalid;
                break;
        }

        return response;
    }

    public async Task<MercenaryLevelUpResponse> MercenaryLevelUpAsync(MercenaryLevelUpRequest request)
    {
        MercenaryLevelUpResponse response = new();

        var definition = _mercenaryService.GetMercenaryDefinitionById(request.mercenaryId);
        if (definition == null)
        {
            response.result = ResultCode.InvalidId;
            return response;
        }

        var pvo = _mercenaryService.GetMercenaryPVOById(request.mercenaryId);
        if (pvo == null)
        {
            response.result = ResultCode.Invalid;
            return response;
        }

        if (pvo.isOwned == false)
        {
            response.result = ResultCode.NotOwned;
            return response;
        }

        var cost = _mercenaryService.GetLevelUpCost(pvo.level, request.targetLevel);

        var checkResult = _mercenaryService.CheckLevelUp(pvo.level, request.targetLevel, _userService.level, _userService.gold);
        if (checkResult != ResultCode.Success)
        {
            response.result = checkResult;
            return response;
        }

        await _mercenaryService.LevelUpAsync(request.mercenaryId, request.targetLevel, cost);

        await _userService.ChangeGold(-cost);

        response.mercenary = SnapshotMercenary(request.mercenaryId);
        response.user = _userService.GetUser();
        response.result = ResultCode.Success;

        return response;
    }

    public async Task<MercenaryLevelResetResponse> MercenaryLevelResetAsync(MercenaryLevelResetRequest request)
    {
        MercenaryLevelResetResponse response = new();

        var definition = _mercenaryService.GetMercenaryDefinitionById(request.mercenaryId);
        if (definition == null)
        {
            response.result = ResultCode.InvalidId;
            return response;
        }

        var pvo = _mercenaryService.GetMercenaryPVOById(request.mercenaryId);
        if (pvo == null)
        {
            response.result = ResultCode.Invalid;
            return response;
        }

        if (pvo.isOwned == false)
        {
            response.result = ResultCode.NotOwned;
            return response;
        }

        await _userService.ChangeGold(pvo.useLevelUpGold);

        await _mercenaryService.LevelResetAsync(request.mercenaryId);

        response.mercenary = SnapshotMercenary(request.mercenaryId);
        response.user = _userService.GetUser();
        response.result = ResultCode.Success;

        return response;
    }

    public async Task<MercenaryGradeUpResponse> MercenaryGradeUpAsync(MercenaryGradeUpRequest request)
    {
        MercenaryGradeUpResponse response = new();
        var definition = _mercenaryService.GetMercenaryDefinitionById(request.mercenaryId);
        if (definition == null)
        {
            response.result = ResultCode.InvalidId;
            return response;
        }
        var pvo = _mercenaryService.GetMercenaryPVOById(request.mercenaryId);
        if (pvo == null)
        {
            response.result = ResultCode.Invalid;
            return response;
        }
        if (pvo.isOwned == false)
        {
            response.result = ResultCode.NotOwned;
            return response;
        }
        var checkResult = _mercenaryService.CheckGradeUp(pvo.grade, request.targetGrade, pvo.shardCount);
        if (checkResult != ResultCode.Success)
        {
            response.result = checkResult;
            return response;
        }
        await _mercenaryService.GradeUpAsync(request.mercenaryId, request.targetGrade);

        response.mercenary = SnapshotMercenary(request.mercenaryId);
        response.result = ResultCode.Success;

        return response;
    }
}
