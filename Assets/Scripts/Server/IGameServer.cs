using System;
using System.Collections.Generic;
using System.Threading.Tasks;


// 서버 API만 노출한다. 데이터 주입 등 Mock 전용 기능은 IMockServerSetup에 둔다.
public interface IGameServer : IDisposable
{
    // Initialize
    Task<InitializeResponse> InitializeAsync(InitializeRequest request);

    // mercenary
    Task<MercenaryAcquireResponse> MercenaryAcquireAsync(MercenaryAcquireRequest request);
    Task<MercenaryLevelUpResponse> MercenaryLevelUpAsync(MercenaryLevelUpRequest request);
    Task<MercenaryLevelResetResponse> MercenaryLevelResetAsync(MercenaryLevelResetRequest request);
    Task<MercenaryGradeUpResponse> MercenaryGradeUpAsync(MercenaryGradeUpRequest request);

    Task<List<MercenaryPVO>> GetMercenariesAsync();

    // purchase
    Task<PurchaseResponse> PurchaseAsync(PurchaseRequest request);

    // gacha
    Task<GachaResponse> GachaAsync(GachaRequest request);


#if DEBUG_MODE
    Task<DebugAddUserExpResponse> DebugUserAddExpAsync();
    Task<DebugAddGoldResponse> DebugAddGoldAsync();
    Task<DebugAddGemResponse> DebugAddGemAsync();
    Task<List<MercenaryPVO>> DebugUnlockAllMercenariesAsync();
    Task<List<MercenaryPVO>> DebugAddShardAsync(int amount);
#endif
}
