// 구매 제한 규칙. 클라이언트 사전 검증, 서버 검증, UI 표시가 함께 사용한다.
public static class ShopLimitRule
{
    /// <summary> 현재 시각 기준으로 유효한 구매 횟수. 일일 상품은 UTC 날짜가 바뀌면 0 </summary>
    public static int GetPurchaseCount(ShopLimitType limitType, ProductPVO pvo, long now)
    {
        if (limitType == ShopLimitType.Daily && TimeUtil.IsSameDayUTC(pvo.lastResetTime, now) == false)
        {
            return 0;
        }

        return pvo.purchaseCount;
    }
}
