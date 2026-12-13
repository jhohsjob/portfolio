// 클라이언트 사전 검증, 서버 응답, UI 에러 문구가 함께 쓰는 단일 결과 코드.
// 에러 문구는 ErrorCodeTable에서 enum 이름(ToString)을 키로 조회한다.
public enum ResultCode
{
    Success = 0,

    // 공통
    Invalid,
    InvalidId,

    // 용병
    NotOwned,
    AlreadyOwned,
    MaxLevel,
    InvalidLevel,
    MaxGrade,
    InvalidGrade,

    // 재화 / 재료
    NotEnoughGold,
    NotEnoughGem,
    NotEnoughShard,
    NotEnoughTicket,

    // 상점 / 가챠
    PurchaseLimitExceeded,
    InvalidDrawCount,
}
