// 서버가 지급한 보상. ScriptableObject(RewardBase) 대신 ID 기반으로 주고받는다.
public class GrantedReward
{
    public RewardType type;
    public int id;       // Mercenary : mercenaryId
    public int amount;   // Gold / Gem : 수량, Mercenary : 조각 수
}
