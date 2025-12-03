# Common (.NET Standard 2.1)

## 개요

.NET Standard 2.1 기반의 공용 게임 로직 라이브러리입니다. Unity(클라이언트)와 .NET Core(서버)가 공유하는 핵심 게임 로직을 포함합니다.

## 디렉토리 구조

```
Common/
├── SuddenEarthDefense.Common/
│   ├── GameLogic/         게임 핵심 로직
│   ├── Interfaces/        IGameController 등 인터페이스
│   ├── Models/            데이터 모델
│   └── Controllers/       LocalGameController, RemoteGameController
└── README.md
```

## 개발 환경 설정

### 필수 요구사항
- .NET Standard 2.1 SDK
- Visual Studio 2022 (또는 Rider)

### 프로젝트 열기
```bash
cd Common/SuddenEarthDefense.Common
dotnet restore
```

## 프로젝트 특징

### 플랫폼 독립적
- .NET Standard 2.1을 사용하여 Unity와 .NET Core 모두에서 사용 가능
- Unity의 .NET Standard 2.1 지원 활용

### 순수 C# 로직
- Unity 의존성 없음 (UnityEngine 네임스페이스 사용 안 함)
- 전투, 이동, 상점 확률, 몬스터 스폰 등 순수 게임 로직만 포함

## 주요 컴포넌트

### Interfaces/
- `IGameController`: 게임 로직 추상화 인터페이스
  - 싱글/멀티 모드가 동일한 방식으로 로직을 호출

### Controllers/
- `LocalGameController`: 싱글 모드용 컨트롤러
  - 내부에서 직접 게임 시뮬레이션 로직 수행
  - Input → Logic Update → Rendering이 즉시 이루어짐 (Zero Latency)

- `RemoteGameController`: 멀티 모드용 컨트롤러 (클라이언트 측)
  - Input 발생 시 서버로 Protobuf 패킷 전송
  - 서버로부터 수신한 WorldSnapshot 패킷을 기반으로 상태 동기화
  - Client Prediction 지원

### GameLogic/
- 전투 시스템
- 이동 시스템
- 상점 확률 계산
- 몬스터 스폰 로직
- 라운드 관리

### Models/
- 게임 데이터 모델
- 유닛 정보
- 몬스터 정보
- 게임 상태

## Client에서 사용하기

### DLL 빌드
```bash
cd Common/SuddenEarthDefense.Common
dotnet build -c Release
```

### Unity에 DLL 복사
1. 빌드된 DLL을 `Client/Assets/Plugins/Shared.Logic/` 디렉토리에 복사
2. Unity가 자동으로 DLL을 인식하고 로드합니다

### 스크립트에서 사용
```csharp
using SuddenEarthDefense.Common.Interfaces;
using SuddenEarthDefense.Common.Controllers;

public class GameManager : MonoBehaviour
{
    private IGameController gameController;
    
    void Start()
    {
        // 싱글 모드
        gameController = new LocalGameController();
        gameController.Initialize();
    }
}
```

## Server에서 사용하기

### 프로젝트 참조
`SuddenEarthDefense.Server.csproj`에서 프로젝트 참조:

```xml
<ProjectReference Include="..\..\Common\SuddenEarthDefense.Common\SuddenEarthDefense.Common.csproj" />
```

### 코드에서 사용
```csharp
using SuddenEarthDefense.Common.Interfaces;
using SuddenEarthDefense.Common.Controllers;

// 서버에서 게임 로직 실행
var gameController = new LocalGameController();
gameController.Initialize();
gameController.Update(deltaTime);
```

## 빌드 및 배포

### 디버그 빌드
```bash
dotnet build
```

### 릴리즈 빌드
```bash
dotnet build -c Release
```

### DLL 출력 경로
빌드된 DLL은 `bin/Release/netstandard2.1/SuddenEarthDefense.Common.dll`에 생성됩니다.

## 아키텍처 원칙

### 1. 단일 책임 원칙
- 각 클래스는 하나의 책임만 가집니다
- 게임 로직과 렌더링 로직을 분리합니다

### 2. 의존성 역전 원칙
- `IGameController` 인터페이스를 통해 추상화
- 구체적인 구현은 Client/Server에서 주입

### 3. 플랫폼 독립성
- Unity나 서버 특정 코드를 포함하지 않습니다
- 순수 C# 로직만 포함합니다

## 참고사항

- Unity의 .NET Standard 2.1 지원을 활용합니다
- 서버와 클라이언트가 동일한 로직을 사용하여 동기화 문제를 최소화합니다
- 모든 게임 로직의 유일한 소스(Source of Truth)입니다

