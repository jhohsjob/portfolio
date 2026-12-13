using System;
using System.Threading.Tasks;


public class MockPurchaseHandler
{
    private MockPurchaseDomain _purchaseService;
    private MockUserDomain _userService;

    public MockPurchaseHandler(MockPurchaseDomain purchase, MockUserDomain user)
    {
        _purchaseService = purchase;
        _userService = user;
    }

    public async Task<PurchaseResponse> PurchaseAsync(PurchaseRequest request)
    {
        PurchaseResponse response = new();

        var product = _purchaseService.GetProductDefinitionById(request.productId);
        if (product == null)
        {
            response.result = ResultCode.InvalidId;
            return response;
        }

        var pvo = _purchaseService.GetProductPVOById(product.Id);
        if (pvo == null)
        {
            response.result = ResultCode.Invalid;
            return response;
        }

        switch (product.purchaseType)
        {
            case PurchaseType.Free:
                break;

            case PurchaseType.Currency:
                var checkCurrency = CheckCurrency(product);
                if (checkCurrency != ResultCode.Success)
                {
                    response.result = checkCurrency;
                    return response;
                }
                break;

            case PurchaseType.IAP:
                // todo : 영수증 처리?
                break;
        }

        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var checkLimit = CheckLimit(product, ShopLimitRule.GetPurchaseCount(product.limitType, pvo, now));
        if (checkLimit != ResultCode.Success)
        {
            response.result = checkLimit;
            return response;
        }

        if (product.purchaseType == PurchaseType.Currency)
        {
            switch (product.currencyType)
            {
                case CurrencyType.Gold:
                    await _userService.ChangeGold(-product.price);
                    break;

                case CurrencyType.Gem:
                    await _userService.ChangeGem(-product.price);
                    break;
            }
        }

        foreach (var reward in product.rewards)
        {
            await GrantReward(reward);
        }

        await _purchaseService.AddPurchaseCount(product.Id);

        response.product = new ProductPVO(_purchaseService.GetProductPVOById(product.Id));
        response.user = _userService.GetUser();
        response.result = ResultCode.Success;

        return response;
    }

    private ResultCode CheckCurrency(ProductDefinition product)
    {
        ResultCode result = ResultCode.Success;

        switch (product.currencyType)
        {
            case CurrencyType.Gold:
                if (_userService.gold < product.price)
                {
                    result = ResultCode.NotEnoughGold;
                }
                break;

            case CurrencyType.Gem:
                if (_userService.gem < product.price)
                {
                    result = ResultCode.NotEnoughGem;
                }
                break;
        }

        return result;
    }

    private ResultCode CheckLimit(ProductDefinition product, int purchaseCount)
    {
        ResultCode result = ResultCode.Success;

        switch (product.limitType)
        {
            case ShopLimitType.None:
                break;

            case ShopLimitType.Daily:
            case ShopLimitType.Lifetime:
                if (purchaseCount >= product.purchaseLimit)
                {
                    result = ResultCode.PurchaseLimitExceeded;
                }
                break;
        }

        return result;
    }

    private async Task<ResultCode> GrantReward(RewardBase reward)
    {
        ResultCode result = ResultCode.Success;

        switch (reward.type)
        {
            case RewardType.Gold:
                {
                    if (reward is not CurrencyReward currency)
                    {
                        result = ResultCode.Invalid;
                        return result;
                    }
                    await _userService.ChangeGold(currency.amount);
                }
                break;

            case RewardType.Gem:
                {
                    if (reward is not CurrencyReward currency)
                    {
                        result = ResultCode.Invalid;
                        return result;
                    }

                    await _userService.ChangeGem(currency.amount);
                }

                break;

            // todo : 상점 용병 판매 시 AddShard/Acquire 연결
            case RewardType.Mercenary:
                {
                    if (reward is not MercenaryReward mercenary)
                    {
                        result = ResultCode.Invalid;
                        return result;
                    }
                }

                break;
        }

        return result;
    }
}
