using System;
using System.Collections.Generic;
using System.Threading.Tasks;


public class GachaResultData
{
    public ResultCode result;
    public IReadOnlyList<GrantedReward> rewards;
}

public class GachaService : IDisposable
{
    public sealed class Deps
    {
        public IGameServer gameServer;
        public User user;
        public ICurrencyService currencyService;
        public GachaCatalog gachaCatalog;
        public MercenaryCatalog mercenaryCatalog;
    }


    private User _user;
    private IGameServer _gameServer;
    private ICurrencyService _currencyService;
    private GachaCatalog _gachaCatalog;
    private MercenaryCatalog _mercenaryCatalog;

    public GachaService(Deps deps)
    {
        _gameServer = deps.gameServer;
        _user = deps.user;
        _currencyService = deps.currencyService;
        _gachaCatalog = deps.gachaCatalog;
        _mercenaryCatalog = deps.mercenaryCatalog;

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

    public async Task<GachaResultData> GachaAsync(int id, int count)
    {
        var gacha = _gachaCatalog.GetById(id);
        if (gacha == null)
        {
            return new GachaResultData { result = ResultCode.InvalidId };
        }

        ResultCode notEnoughResult = gacha.currencyType switch
        {
            CurrencyType.Gold => ResultCode.NotEnoughGold,
            CurrencyType.Gem => ResultCode.NotEnoughGem,
            _ => ResultCode.Invalid
        };

        if (notEnoughResult == ResultCode.Invalid)
        {
            return new GachaResultData { result = ResultCode.Invalid };
        }

        if (_currencyService.HasEnough(gacha.currencyType, gacha.price * count) == false)
        {
            return new GachaResultData { result = notEnoughResult };
        }

        GachaRequest request = new GachaRequest
        {
            gachaId = id,
            drawCount = count
        };

        var response = await _gameServer.GachaAsync(request);

        if (response.result == ResultCode.Success)
        {
            _gachaCatalog.ApplyPVO(response.gachaPVO);

            _user.ApplyPVO(response.userPVO);
            _mercenaryCatalog.ApplyPVOs(response.mercenaryPVOs);

            return new GachaResultData
            {
                result = ResultCode.Success,
                rewards = response.rewards
            };
        }

        return new GachaResultData { result = response.result };
    }
}
