using System.Collections.Generic;


public class GachaResponse
{
    public ResultCode result;
    public GachaPVO gachaPVO;
    public UserPVO userPVO;
    public Dictionary<int, MercenaryPVO> mercenaryPVOs;
    public List<GrantedReward> rewards;
}
