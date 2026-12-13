using System.Collections.Generic;


// MockGameServer가 클라이언트 데이터 테이블을 받아 서버 규칙으로 사용하기 위한 입구.
// 실제 서버로 교체하면 이 인터페이스와 호출부(GameDataLoader)만 제거하면 된다.
public interface IMockServerSetup
{
    void SetupLevels(List<UserLevelData> userLevels);
    void SetupMercenaries(Dictionary<int, MercenaryDefinition> mercenaries);
    void SetupMercenaryLevels(List<MercenaryLevelData> mercenaryLevels);
    void SetupMercenaryGrades(List<MercenaryGradeData> mercenaryGrades);
    void SetupShopItems(IReadOnlyList<ShopItemDefinition> shopItems);
    void SetupGacha(Dictionary<int, GachaDefinition> gachas);
}
