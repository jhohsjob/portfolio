# Portfolio

Unity 6 기반으로 제작한 개인 게임 클라이언트 포트폴리오 프로젝트입니다.

단순한 기능 구현보다 **구조 설계, 의존성 관리, 유지보수성, 확장성**에 중점을 두고 개발하고 있습니다.

실제 게임 프로젝트에서 발생할 수 있는 요구사항을 가정하여 **DI 기반 클라이언트 구조, MVP 패턴, Addressables, ScriptableObject 데이터 설계, 서버-클라이언트 구조(Mock), Object Pooling, UI Framework, 전투 시스템(속성 성장 · 시너지 · 액티브 스킬), 가챠/상점/용병 성장 시스템, 로컬라이제이션** 등을 구현했습니다.

---

# Preview

* Unity 6 기반 모바일 게임 클라이언트 (Android Portrait)
* 서바이벌 형태의 전투 (조이스틱 이동 / Dash / 자동 스킬 / 속성 액티브 스킬)
* 속성 수집 → 선택 강화 → 조합 시너지
* 용병 획득 · 레벨업 · 등급업(조각) 성장 시스템
* 상점(일일/평생 구매 제한) 및 가챠(가중치 기반 뽑기)
* MockGameServer 기반 서버-클라이언트 구조 (JSON 파일 영속화)
* Addressables 기반 리소스 관리 + Unity Localization (ko / en)
* DI + MVP 기반 UI 구조
* 공용 제네릭 Object Pool
* ShaderLab / HLSL 기반 커스텀 셰이더

---

# Tech Stack

| Category     | Stack                                          |
| ------------ | ---------------------------------------------- |
| Engine       | Unity 6000.6.3f1                               |
| Language     | C#                                             |
| Rendering    | URP / ShaderLab / HLSL                         |
| Platform     | Android                                        |
| Architecture | DI / MVP / Session & Context                   |
| Data         | ScriptableObject / PVO / Newtonsoft.Json       |
| Asset System | Addressables                                   |
| Async        | UniTask / async-await                          |
| UI           | Unity UGUI / TextMeshPro                       |
| Input        | Unity Input System / On-screen Joystick        |
| Localization | Unity Localization (SmartFormat)               |
| Animation    | DOTween / Animator                             |

---

# Architecture

## Context / Session 기반 클라이언트 구조

Singleton 중심의 접근에서 벗어나, 수명(Lifetime)별로 Context를 분리하여 의존성을 관리합니다.

```text
AppRoot (static)
 └── AppContext                    앱 수명 (GlobalRoot, DontDestroyOnLoad)
      ├── IAssetService
      ├── Storage / SaveService    로컬 설정 저장
      ├── ILocaleService
      ├── ISoundService
      └── IDeviceSettings

GameSession                        게임 세션 수명
 └── GameContext
      ├── IGameServer (MockGameServer)
      ├── User / ICurrencyService
      ├── MercenaryService / PurchaseService / GachaService / StageService
      ├── Mercenary / Monster / Projectile / DropItem Catalog
      ├── Gacha / Stage / Element Catalog
      ├── ISceneService / IPopupService
      └── GameDataLoader

BattleSession                      전투 1회 수명
 ├── BattleState / BattleFlow / StageRunner
 ├── ActorWorld (Spawner 묶음)
 └── BattleContext (IBattleEnvironment)
```

* `AppContext`: 앱 전체 수명 객체를 소유. `AppRoot.EnsureCreated`가 보존/중복 파괴 담당
* `GameSession`: 세션 시작/종료 시 `GameContext`를 생성/해제
* `BattleSession`: 전투 시작 시 생성, 종료 시 `CancellationToken` 취소 및 월드 정리
* 각 Scene / Presenter는 `Deps` 객체로 필요한 서비스만 명시적으로 주입받음
* 인터페이스(`IAssetService`, `ISceneService`, `IPopupService`, `ISoundService`, `IBattleState` 등)를 통한 서비스 추상화

## Boot Flow

`BootLauncher`가 가중치가 있는 단계별 초기화를 수행하고, `BootProgress`가 진행률을 보간하여 UI에 전달합니다.

```text
Addressables Init (25%)
  → Localization Init (10%)
  → Preload Assets (25%, "Preload" 라벨)
  → Load Data (20%, 테이블 병렬 로드 + Storage 로드)
  → Server Init (20%, InitializeAsync → PVO 반영)
```

단계 실패 시 `BootException`으로 실패 지점을 식별할 수 있습니다.

---

# Server / Client

실제 서버가 없는 개발 환경에서도 서버-클라이언트 구조를 유지할 수 있도록 `MockGameServer`를 구현했습니다.

```text
Client (Service)
  │  Request
  ▼
IGameServer
  │
  ▼
MockGameServer
  ├── Handler : 요청 검증 / 결과 코드 / Response 조립
  │     ├── MockUserHandler
  │     ├── MockMercenaryHandler
  │     ├── MockPurchaseHandler
  │     └── MockGachaHandler
  └── Domain  : 데이터 변경 / 저장
        ├── MockUserDomain
        ├── MockMercenaryDomain
        ├── MockPurchaseDomain
        └── MockGachaDomain
              └── JsonFileStorage / JsonListStorage (tmp 쓰기 → Replace/Move 원자적 저장)
```

클라이언트가 로컬 데이터를 직접 수정하지 않고 **Request → 서버 검증 → Response(PVO) → 클라이언트 반영** 흐름을 따르도록 구현하여, 이후 실제 네트워크 서버로 교체할 수 있도록 구성했습니다.

### 주요 기능

* 서버 API(`IGameServer`)와 Mock 전용 데이터 주입(`IMockServerSetup`) 분리
* 클라이언트 사전 검증 · 서버 응답 · 에러 문구가 함께 쓰는 단일 `ResultCode`
* `ResultCode` 이름을 키로 `ErrorCodeTable`에서 에러 문구 조회
* 보상은 ScriptableObject 대신 ID 기반 DTO(`GrantedReward`)로 전달
* 구매 제한 규칙(`ShopLimitRule`)을 클라이언트 / 서버 / UI가 공유 (일일 상품 UTC 기준 초기화)

---

# Player Data

게임 데이터를 런타임 객체와 분리하기 위해 PVO 구조를 사용했습니다.

```text
InitializeResponse
 ├── UserPVO
 ├── MercenaryPVO
 ├── ProductPVO
 └── GachaPVO
```

`User`는 PVO 반영 시 Gold/Gem/Exp 변경 이벤트를 발행하고, `CurrencyService`가 이를 구독하여 UI에 재화 변화를 전달합니다.

---

# Mercenary System

용병 데이터를 `ScriptableObject` 기반 Definition과 런타임 PVO로 분리했습니다.

```text
MercenaryDefinition (ScriptableObject)
        │
        ▼
    Mercenary (Role<T>)  ◀── ApplyPVO ── MercenaryPVO
```

* 용병 목록 및 보유 여부 관리 / 획득(기본 지급, 가챠)
* 레벨업 (1레벨 / 길게 눌러 연속 / 최대 레벨까지)
* 레벨 초기화 (사용한 골드 환급)
* 등급업 (조각 누적 기반, 진행도 표시)
* 유저 레벨 / 보유 골드에 따른 최대 레벨 계산
* 성장 스탯 (`value + growth * (level - 1)`) 및 전투력 계산(`CombatPowerCalculator`)
* 용병별 스킬 트리 · 속성 스킬 세트 · 대시 횟수/쿨타임 설정
* 스킬 정보 표시, 좌우 스와이프로 용병 전환

레벨/등급 규칙은 `MercenaryLevelSystem`, `MercenaryGradeSystem`으로 분리하여 클라이언트 사전 검증과 서버 검증이 **같은 규칙**을 사용합니다.

---

# Shop / Gacha

### Shop

* `ShopItemDefinition`(진열 단위) → `ProductDefinition`(상품) → `RewardBase`(보상: Currency / Mercenary)
* 구매 타입: Free / Currency / Ad / IAP (Ad · IAP 결제 연동은 미구현), 제한 타입: None / Daily / Lifetime
* 상품 PVO 변경 이벤트로 UI 갱신, 중복 구매 요청 방지

### Gacha

* `GachaDefinition`의 가중치(weight) 기반 추첨, 1회 / 10회 뽑기
* 재화 부족, 잘못된 뽑기 횟수, 보상 데이터 검증 및 지급 실패 시 재화 환불
* 뽑기 결과 팝업에서 연속 뽑기 지원
* 에디터 확장: 가중치 → 확률(%) 자동 계산 및 합계 검증 (`GachaDefinitionEditor`)

---

# Combat System

전투 시스템은 Role(데이터)과 Actor(런타임 객체)를 분리하여 설계했습니다.

```text
Role (RoleDefinition → Role<TData>)          Actor (ActorBase → Actor<TRole>)
 ├── Mercenary                                ├── Player
 ├── Monster                                  ├── Enemy
 ├── Projectile                               ├── ActorProjectile
 └── DropItem (Element / Gold)                └── ActorDIElement / ActorDIGold
```

### 전투 흐름

```text
BattleScene
 └── BattleSession
      ├── BattleFlow      Ready → Running → Win / Lose
      ├── StageRunner     스테이지 클리어 조건(Runtime) 실행
      └── ActorWorld
           ├── ActorSpawner      풀링 / ID / 렌더 순서
           ├── EnemySpawner      가중치 기반 몬스터 스폰
           ├── DropItemSpawner   가중치 기반 드롭 아이템
           └── MapLevelManager   스폰 횟수 기반 맵 레벨 진행
```

### 주요 내용

* `ActorStateModel` 상태 전이 테이블 (Idle / Move / Dash / Die)
* `IMoveBehaviour` 전략 패턴: Straight / Orbit / Homing / GroundZone / ChaseTarget / Direction
* 자동 스킬 (`Skill`, `Skill01~03`, `MultiShotSkill`): 연사 / 다중 발사 / 궤도 / 소멸 시 추가 발사체
* `DashAbility`: 횟수 / 쿨타임, 대시 중 충돌 해제, 셰이더 연출
* `DamageCalculator`: 공격력 × 배율, 치명타, 방어력 감쇠
* 스테이지 클리어 조건을 `StageClearCondition`(SO) → `Runtime` 구조로 분리 (예: 처치 수)
* 카메라 맵 경계 클램프, 화면 밖 액터 애니메이션·HP바 비활성화(`RenderCheck`, Frustum)

---

# Element System

몬스터가 떨어뜨리는 속성(Water / Nature / Fire)을 모아 **강화에 쓸지, 액티브 스킬에 쓸지** 선택합니다. 두 행동은 같은 스톡을 소모합니다.

```text
속성 드롭 획득 → ElementCollector (스톡)
                  ├── 레벨업   : 비용 소모 → 레벨 효과 → 시너지 판정
                  └── 속성 스킬 : 스톡 3 / 6 / 9 → 1 / 2 / 3단계
```

* **레벨업**: 상단 UI에서 속성을 선택해 강화. 레벨별 필요 개수와 효과는 `ElementDefinition`에서 설정
* **시너지**: 두 속성이 모두 2레벨 이상이면 1회 발동하여 유지

| 조합 | 효과 |
| --- | --- |
| Water + Fire | 대시 시작 위치에 장판 생성 |
| Water + Nature | 초당 체력 회복 |
| Nature + Fire | 공격력 · 최대 체력 증가 |

* **속성 스킬**: 스톡이 가장 많은 속성(동률이면 조합)에 따라 스킬 결정. `ElementSkillSet`이 비트마스크로 조회하며, `baseSet`으로 용병별 일부 스킬만 덮어쓸 수 있음
* **몬스터 속성 마커**: 드롭 비중이 높은 속성을 링 색상으로 표시하여 사냥 대상을 고를 수 있음

### 설계

```text
PlayerElementController   수집 / 레벨업 / 시너지 / 시전
PlayerEffectReceiver      IElementEffectTarget 구현 (스탯 / 대시 / 스킬 / 체력)
ElementEffectDefinition   효과 단위 SO (Attack, MaxHp, MoveSpeed, Dash, Heal, HpRegen ...)
```

* 효과를 상태 없는 SO로 분리하여 레벨 · 시너지 · 속성 스킬이 같은 에셋을 조합
* `Player`는 입력과 생명주기를 담당하고, 속성 로직은 별도 클래스로 분리

---

# Object Pooling

제네릭 `ComponentPool<T>`로 풀링을 통일하여 `Instantiate` 및 GC 발생을 줄입니다.

* prewarm / 확장 단위 / 최대 대기 수, 생성 · 대여 · 반환 · 파괴 콜백 설정
* 에디터와 `DEBUG_MODE`에서 이중 반환 감지
* `PoolRegistry` + `PoolDebugOverlay`로 풀별 active / pooled / peak 확인

| 대상 | 구현 |
| --- | --- |
| Projectile / Monster / DropItem | `ActorSpawner` (Role ID별 `ComponentPool`) |
| HP Bar | `HpBarController` (`ComponentPool` + 로딩 대기 큐) |
| 용병 미리보기 | `MercenaryViewPool` (`ComponentPool`) |
| Scroll Item | `InfiniteScrollBase` (가시 영역 기반 재사용) |
| WaitForSeconds | `WaitCache` |

---

# MVP + UI Framework

```text
UI
 ├── View       화면 표현 / 이벤트 노출 (Action, event)
 └── Presenter  게임 로직 / Service 호출 / View 갱신 (IDisposable)
```

* Lobby: `UILobbyPresenter` → Top / Middle(Barrack, Battle, Shop, Gacha) Presenter
* Battle: `UIBattlePresenter` → Top / Dash / ElementSkill Presenter, HpBar 컨트롤러
* `PopupService`: 주소 기반 동적 생성, 팝업 스택, 알파 마스크 페이드, 닫힘 애니메이션
* `InfiniteScrollBase` → Vertical / Horizontal (풀링, 스냅, Center Scale, Provider / Factory 분리)
* `UIHorizontalMenuFitter`, `UITabGroup`, `UILongPressButton`, `UIDrag`
* 설정 팝업: 언어 / BGM / SFX 볼륨 (`DeviceSettings` 지연 저장)

---

# Addressables / Sound

* `IAssetService` / `AssetLoadingTask` 기반 비동기 로딩 및 해제
* `Preload` 라벨 리소스를 `PreloadCache`로 세션 동안 상주 관리
* 데이터 테이블을 Addressables로 병렬 로드 (`GameDataLoader`)
* 그룹 분리: Default Local / Local Game Data / Local Popup / Localization
* `SoundService`: `SoundDefinition` 기반 BGM / SFX 재생, 씬 전환 시 BGM 교체

---

# Data Driven Design

```text
DefinitionBase (_id)
 ├── RoleDefinition → Mercenary / Monster / Projectile / DropItem
 ├── ElementDefinition / ElementSynergyDefinition / ElementSkillDefinition
 ├── StageDefinition / GachaDefinition / ProductDefinition / SoundDefinition

ScriptableObject
 ├── ElementEffectDefinition / ElementSkillSet
 ├── MapDefinition / MapLevelDefinition / SpawnDefinition
 ├── ShopItemDefinition / RewardBase / SkillDefinition / SkillTreeDefinition

IdSyncTable → *DefinitionTable (SerializableDictionary<int, T>)
```

* `RoleFactory` / `*Catalog`가 Definition을 런타임 객체로 구성 (Role은 `DeepCopy`로 원본 보호)
* `IdSyncTableEditor`: 테이블 키를 Definition ID와 일괄 동기화
* `UserLevelTableEditor` / `MercenaryLevelTableEditor` / `MercenaryGradeTableEditor`: 테이블 생성
* `SpawnDefinitionEditor`: 스폰 / 드롭 가중치 합계 자동 표시
* `TMPFontChangerWindow`: 씬 / 프리팹 TMP 폰트 일괄 교체

---

# Localization

* Unity Localization 기반 ko / en (Common, Mercenary, Monster, Projectile, Shop, DropItem, Skill, Stat, ErrorCode, Synergy, ElementSkill)
* Definition ID 기반 키 생성 (`name_{id}`, `desc_{id}`)
* SmartFormat 인자 지원, `LocalizationHelper` 캐시, 로케일 변경 시 UI 갱신

---

# Debug

`DEBUG_MODE` 조건부 컴파일로 빌드에서 제외할 수 있습니다.

| 기능 | 조작 |
| --- | --- |
| 유저 EXP / Gold 추가 | 드래그 가능한 원형 Debug Console |
| 속성 추가 (Water / Nature / Fire) | `1` / `2` / `3` (`Shift`: 다음 레벨 비용까지) |
| 속성 자동 획득 | `U` |
| 적 일시정지 | `P` |
| 스테이지 즉시 클리어 | `O` |

---

# Shader

* `Flash`: 피격 시 색상 플래시 (MaterialPropertyBlock)
* `Dash`: 방향 기반 블러 + 알파 페이드 대시 잔상
* `Map`: 월드 좌표 기반 타일링 맵 텍스처
* 로비 배경: `Graphics.RenderSprite` 기반 다중 레이어 패럴랙스 스크롤

---

# Project Structure

```text
Assets
 ├── Scripts
 │    ├── Boot            BootLauncher / GlobalRoot / SoundRoot
 │    ├── Core            AppRoot / Context / Session / Systems / Constants
 │    ├── Definitions     ScriptableObject 정의 / Table
 │    ├── Runtime         Role / Stage / Gacha 런타임 객체
 │    ├── Battle          Actor / Damage / Map / Spawner
 │    ├── Scene           Boot / Lobby / Battle Scene
 │    ├── UI              Boot / Lobby / Battle / Popup / Shop / Components / Debug
 │    ├── Server          IGameServer / Protocol / Mock
 │    ├── Shader
 │    └── Utils           Pool / Extensions
 ├── Editor               커스텀 에디터 / 도구
 ├── Resource             데이터 / Material / 프리팹
 ├── Localization         String Table / Locale
 ├── AddressableAssetsData
 └── Scenes
```

---

# Development Focus

* 수명(App / Game / Battle)별 Context 분리와 명시적 의존성 주입
* 서버 / 클라이언트 역할 분리 (Handler / Domain, Request / Response / PVO)
* 클라이언트 / 서버가 공유하는 규칙 분리 (Level / Grade / ShopLimit)
* 데이터와 게임 로직 분리 (ScriptableObject Definition → Runtime)
* 유지보수 가능한 MVP UI 구조와 이벤트 Bind / Unbind 관리
* 조합 가능한 전투 확장 구조 (Role / Actor 분리, 이동 · 효과 · 클리어 조건 전략화)
* Addressables 리소스 관리, Object Pooling, 화면 밖 최적화
* 에디터 툴을 통한 데이터 작업 효율화

---

# Run

## Environment

* Unity 6000.6.3f1
* Android Build Support

## Execute

1. 프로젝트 Clone
2. Unity 6000.6.3f1 로 프로젝트 실행
3. Android Platform으로 변경
4. Portrait 환경 설정
5. `01.BootScene`에서 Play

> 저장 데이터를 초기화하려면 에디터 메뉴 `CustomMenu/DataDelete*`를 사용합니다.
> 디버그 기능은 Scripting Define Symbols에 `DEBUG_MODE`를 추가하면 활성화됩니다.

---

# Repository

[GitHub Repository](https://github.com/jhohsjob/portfolio)

---

# Author

**구조 설계와 유지보수성**을 중요하게 생각하며 개발하고 있습니다.

### Interests

* Unity
* C#
* Mobile Game Client
* UI Architecture
* Gameplay System
* Client / Server Architecture
* Shader
