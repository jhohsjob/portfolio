using System;
using System.Collections.Generic;
using System.Threading.Tasks;


public class MockPurchaseDomain
{
    private readonly ProductStorage _productStorage;

    private Dictionary<int, ProductDefinition> _products = new();

    public MockPurchaseDomain()
    {
        _productStorage = new();
    }

    public void SetupShopItems(IReadOnlyList<ShopItemDefinition> shopItems)
    {
        _products.Clear();

        foreach (var shopItem in shopItems)
        {
            foreach (var productItem in shopItem.productItems)
            {
                _products.Add(productItem.Id, productItem);
            }
        }

        _productStorage.SetupProduct(_products);
    }

    public async Task<List<ProductPVO>> InitializeAsync()
    {
        await _productStorage.LoadAsync();

        var list = new List<ProductPVO>();
        foreach (var pvo in _productStorage.pvos)
        {
            list.Add(new ProductPVO(pvo));
        }

        return list;
    }

    public ProductDefinition GetProductDefinitionById(int id)
    {
        _products.TryGetValue(id, out var definition);
        return definition;
    }

    public ProductPVO GetProductPVOById(int id)
    {
        return _productStorage.GetById(id);
    }

    public async Task<bool> AddPurchaseCount(int id)
    {
        var definition = GetProductDefinitionById(id);
        var pvo = GetProductPVOById(id);
        if (definition == null || pvo == null)
        {
            return false;
        }

        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // 날짜가 바뀐 일일 상품은 0부터 다시 센다
        pvo.purchaseCount = ShopLimitRule.GetPurchaseCount(definition.limitType, pvo, now) + 1;
        pvo.totalPurchaseCount += 1;
        pvo.lastPurchaseTime = now;

        if (definition.limitType == ShopLimitType.Daily)
        {
            pvo.lastResetTime = now;
        }

        await _productStorage.UpdateAsync(pvo);

        return true;
    }
}
