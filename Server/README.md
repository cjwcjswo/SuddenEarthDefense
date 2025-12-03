# Server (.NET Core 8.0)

## 개요

.NET Core 8.0 기반의 Authoritative Server(권한 서버)입니다. 멀티플레이 모드에서 모든 게임 로직(이동, 전투, 확률)을 서버가 주도하고 검증하는 구조를 구현합니다.

## 디렉토리 구조

```
Server/
├── SuddenEarthDefense.Server/
│   ├── Program.cs          진입점
│   ├── Network/           TCP 소켓 및 세션 관리
│   ├── Game/              게임 로직 처리
│   └── Protocol/          Protobuf 메시지 정의
└── README.md
```

## 개발 환경 설정

### 필수 요구사항
- .NET 8.0 SDK
- Visual Studio 2022 (또는 Rider)
- Google Protobuf

### 프로젝트 열기
```bash
cd Server/SuddenEarthDefense.Server
dotnet restore
```

## 프로젝트 참조

### Common 라이브러리 참조
`SuddenEarthDefense.Server.csproj`에서 Common 프로젝트를 참조합니다:

```xml
<ProjectReference Include="..\..\Common\SuddenEarthDefense.Common\SuddenEarthDefense.Common.csproj" />
```

## 실행 방법

### 개발 환경
```bash
cd Server/SuddenEarthDefense.Server
dotnet run
```

### 프로덕션 빌드
```bash
dotnet build -c Release
dotnet publish -c Release -o ./publish
```

## 네트워크 아키텍처

### TCP 소켓 통신
- 커스텀 세션 관리
- 비동기 I/O 처리
- 패킷 직렬화/역직렬화 (Protobuf)

### 게임 세션 관리
- 플레이어 세션 생성/삭제
- 게임 룸 관리 (협력 모드 2인, 경쟁 모드 4~8인)
- 게임 상태 동기화

### 권한 검증 (Authoritative)
- 모든 게임 로직을 서버에서 실행
- 클라이언트 입력을 검증
- 월드 상태 스냅샷 전송 (20Hz)

## 주요 컴포넌트

### Network/
- `TcpServer`: TCP 리스너 및 연결 관리
- `SessionManager`: 클라이언트 세션 관리
- `PacketHandler`: 패킷 처리 라우팅

### Game/
- `GameSession`: 게임 세션 로직
- `GameStateManager`: 게임 상태 관리
- `PlayerManager`: 플레이어 관리

### Protocol/
- Protobuf 메시지 정의 파일 (`.proto`)
- 자동 생성된 C# 클래스

## 프로토콜 설계

### 패킷 타입
- `InputPacket`: 클라이언트 입력 (배치, 리롤 등)
- `WorldSnapshot`: 서버 게임 상태 스냅샷
- `GameEvent`: 게임 이벤트 (라운드 시작, 보스 등장 등)

## 동기화 전략

### Deterministic Simulation
- 서버와 클라이언트가 동일한 난수 시드(Seed)를 공유
- 동일한 입력에 대해 동일한 결과 보장

### Interpolation
- 서버 틱(20Hz) 사이의 공백을 클라이언트에서 선형 보간
- 부드러운 움직임 구현

## 배포

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
# TODO: Dockerfile 작성
```

### 클라우드 배포
- AWS/Azure 호스팅 지원
- 포트: 기본 7777 (설정 가능)

## 참고사항

- 모든 게임 로직은 `SuddenEarthDefense.Common` 라이브러리를 사용합니다
- 서버는 게임 로직의 유일한 권한(Authority)을 가집니다

