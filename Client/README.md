# Client (Unity 프로젝트)

## 개요

Unity 6 (or 2022 LTS) 기반의 클라이언트 프로젝트입니다. 싱글 모드에서는 로컬에서 게임 로직을 직접 실행하고, 멀티 모드에서는 서버와 통신하여 게임을 진행합니다.

## 디렉토리 구조

```
Assets/
├── _Project/              <-- Unity 전용 스크립트
│   ├── Scripts/           (LocalGameController, UIManager 등)
│   ├── Prefabs/           게임 프리팹
│   ├── Scenes/            게임 씬
│   └── Art/               아트 에셋
├── Plugins/                <-- 외부/공용 라이브러리
│   └── Shared.Logic/       <-- 빌드한 DLL 위치
│       └── Shared.Logic.dll
└── ThirdParty/             <-- 에셋 스토어 구매 자료
    ├── DOTween/
    └── PolygonFantasy/
```

## 개발 환경 설정

### 필수 요구사항
- Unity 6 (or 2022 LTS)
- Windows 11 Build
- Visual Studio 2022 (또는 Rider)

### 프로젝트 열기
1. Unity Hub에서 프로젝트 추가
2. `Client` 폴더를 Unity 프로젝트로 열기
3. Unity가 자동으로 프로젝트를 임포트합니다

## Shared Logic DLL 참조 방법

### DLL 빌드
1. `Common/SuddenEarthDefense.Common` 프로젝트를 빌드합니다
2. 빌드된 DLL을 `Assets/Plugins/Shared.Logic/` 디렉토리에 복사합니다

### Unity에서 DLL 사용
- `Assets/Plugins/Shared.Logic/Shared.Logic.dll`을 Unity가 자동으로 인식합니다
- 스크립트에서 `using SuddenEarthDefense.Common.*;`로 네임스페이스를 참조할 수 있습니다

## 빌드 방법

### 개발 빌드
1. File > Build Settings
2. 플랫폼 선택 (Windows)
3. Build 클릭

### 릴리즈 빌드
1. File > Build Settings
2. Player Settings에서 최적화 옵션 설정
3. Build 클릭

## 주요 컴포넌트

### LocalGameController
- 싱글 모드에서 사용하는 게임 컨트롤러
- 로컬에서 게임 로직을 직접 실행

### RemoteGameController
- 멀티 모드에서 사용하는 게임 컨트롤러
- 서버와 통신하여 게임 상태를 동기화

### UIManager
- UI 관리 및 이벤트 처리

## 네트워크 통신

- 프로토콜: Google Protobuf
- 전송 방식: TCP Socket
- 동기화 전략: Deterministic Simulation + Interpolation

## 참고사항

- Unity의 `.meta` 파일은 버전 관리에 포함됩니다
- `Library/`, `Temp/`, `obj/`, `Logs/` 디렉토리는 `.gitignore`에 포함되어 있습니다

