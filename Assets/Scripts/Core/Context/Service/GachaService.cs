using System;
using System.Collections.Generic;
using System.Threading.Tasks;


public class GachaResultData
{
    public GachaResult result;
    public IReadOnlyList<RewardBase> rewards;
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
            return new GachaResultData { result = GachaResult.InvalidId };
        }

        GachaResult notEnoughResult = gacha.currencyType switch
        {
            CurrencyType.Gold => GachaResult.NotEnoughGold,
            CurrencyType.Gem => GachaResult.NotEnoughGem,
            _ => GachaResult.Invalid
        };

        if (notEnoughResult == GachaResult.Invalid)
        {
            return new GachaResultData { result = GachaResult.Invalid };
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

        if (response.result == NetworkResult.SUCCESS)
        {
            _gachaCatalog.ApplyPVO(response.gachaPVO);

            _user.ApplyPVO(response.userPVO);
            _mercenaryCatalog.ApplyPVOs(response.mercenaryPVOs);

            return new GachaResultData
            {
                result = GachaResult.Success,
                rewards = response.rewards
            };
        }

        return new GachaResultData
        {
            result = response.result switch
            {
                NetworkResult.E_GACHA_INVALID => GachaResult.Invalid,
                NetworkResult.E_GACHA_INVALID_ID => GachaResult.InvalidId,
                NetworkResult.E_GACHA_INVALID_DRAW_COUNT => GachaResult.InvalidDrawCount,
                NetworkResult.E_GACHA_NOT_ENOUGH_GOLD => GachaResult.NotEnoughGold,
                NetworkResult.E_GACHA_NOT_ENOUGH_GEM => GachaResult.NotEnoughGem,
                _ => GachaResult.Invalid
            }
        };
    }
}