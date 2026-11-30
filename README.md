# 🌿 PROJECT : Windy Garden 🌿

> “A little garden, a world of your own.”
> 나만의 작은 정원, 나만의 세계

**음악과 함께 나만의 공간을 꾸미는 Unity 기반 3D 픽셀풍 인터랙티브 월드**

## 📖 Project Overview

윈디 가든(Windy Garden)은 다양한 웹 서비스에 연결할 수 있는 **Unity 기반 3D 픽셀풍 게임 시스템** 개발 프로젝트입니다.

3D 공간에 픽셀풍 텍스처와 아이소메트릭 시점을 적용하고, 캐릭터 이동·가구 배치·오브젝트 상호작용·맵 전환·날씨 효과를 공통 모듈로 구현하는 것을 목표로 합니다.

첫 번째 적용 대상은 기존 음원 스트리밍 사이트 **윈디(Windy)**입니다. 사용자가 음악을 감상하면서 자신의 음악방과 정원을 꾸밀 수 있는 인터랙티브 마이페이지를 구현하고자 합니다.

Unity 게임과 웹 서비스의 역할을 분리하고, JavaScript 연결 모듈을 통해 다양한 웹사이트에 적용할 수 있도록 설계합니다.

> Unity·웹 분리 구조로 폴더를 정리했습니다. Unity 폴더는 아직 초기 골격이며, 기존 Phaser·React 예제는 `web/demo`에 보존되어 있습니다. 아래 Unity 기능과 기술 구성은 구현 목표입니다.

## 🎯 Project Goals

- **Reusability:** 특정 웹사이트나 백엔드에 종속되지 않는 게임 시스템 설계
- **Modularity:** 캐릭터·가구 배치·맵·상호작용 기능을 모듈 단위로 분리
- **Customization:** 사용자별 음악방과 정원 꾸미기 및 환경 설정
- **Integration:** 기존 음원 서비스의 로그인·음악 재생·데이터 저장 기능 연동
- **Extensibility:** 연결 모듈과 맵·에셋을 교체하여 다른 웹 서비스로 확장

## ✨ Key Features

다음 기능을 단계적으로 개발할 예정입니다.

| 기능 | 설명 |
|---|---|
| Character System | 캐릭터 이동, 애니메이션, 충돌 및 위치 복원 |
| Furniture System | 가구 선택·이동·회전, 격자 배치 및 겹침 검사 |
| Interaction System | 오브젝트 선택, 의자에 앉기, 스피커 상호작용 |
| Map System | 아이소메트릭 시점의 3D 공간 구성 및 음악방·정원 전환 |
| Environment System | 비·눈·조명 및 낮밤 효과 |
| Save System | 사용자별 공간 설정과 가구 배치 정보 저장·불러오기 |
| Music Integration | 기존 웹 음악 플레이어와 재생 이벤트 연결 |
| Service Integration | 사이트별 연결 모듈을 통한 API 및 이벤트 연동 |

## 🛠 Tech Stack

| 영역 | 기술 | 역할 |
|---|---|---|
| Game Engine | Unity | 3D 공간, 물리, 카메라 및 게임 화면 |
| Game Language | C# | 이동·배치·상호작용 및 게임 상태 관리 |
| Web Runtime | Unity Web 빌드 | 브라우저에서 게임 실행 |
| Web Integration | JavaScript, .jslib | 웹과 Unity 간 데이터·이벤트 전달 |
| Web UI | JSP, HTML, CSS, JavaScript | 기존 윈디 화면과 게임 페이지 |
| Backend | Java, Spring Legacy / Spring MVC | 회원 연동, 정원 조회·저장 API |
| Data Access | MyBatis | SQL 실행 및 데이터 매핑 |
| Database | Oracle | 사용자별 정원과 배치 정보 저장 |
| Communication | REST API, JSON | 서버 통신과 공통 데이터 전달 |
| 3D Modeling | Blender | 캐릭터·가구·배경 모델 제작 |
| Pixel Texture | LibreSprite | 픽셀풍 텍스처와 이미지 제작 |
| Build / Server | Maven, Tomcat | 기존 웹 애플리케이션 빌드·실행 |
| Version Control | Git, GitHub | 소스 코드와 에셋 변경 이력 관리 |

## 🏗 Architecture

### 01. Unity Game System

캐릭터 이동, 가구 배치, 상호작용, 맵 전환 및 환경 효과를 담당합니다. 윈디의 회원 정보나 서버 구현에 직접 의존하지 않으며, 예제 데이터와 로컬 저장으로도 실행할 수 있도록 구성합니다.

### 02. Web Integration Module

JavaScript와 `.jslib`를 통해 Unity 초기화, 데이터 전달, 저장 요청 및 음악 재생 이벤트를 연결합니다. 사이트별 API 호출은 별도 어댑터로 분리합니다.

### 03. Windy Service

기존 Spring Legacy 기반 음원 사이트에서 로그인, 음악 재생, 음반 구매와 정원 조회·저장 API를 담당합니다. 서버는 로그인 사용자의 권한과 저장 데이터를 검증합니다.

```mermaid
flowchart TB
    subgraph Browser["사용자 브라우저"]
        Web["윈디 웹 화면 · 음악 플레이어"]
        Bridge["JavaScript 연결 모듈"]
        Game["Unity 게임"]
        Web <--> Bridge
        Bridge <--> Game
    end
    Bridge <-->|REST API · JSON| Server["Spring MVC · Service"]
    Server <--> Mapper["MyBatis"]
    Mapper <--> DB[(Oracle)]
```

## 📁 Project Structure

`windy-garden`은 Unity 게임과 웹 연결 모듈을 관리합니다. 기존 음원 사이트와 서버 코드는 별도의 `windy` 저장소에서 관리합니다.

현재 폴더 구조입니다. 빈 소스 폴더는 `.gitkeep`으로 유지하며, `builds/web`은 로컬 빌드 출력용으로 Git에서 제외합니다.

```text
windy-garden/
├── unity/
│   └── WindyGarden/
│       ├── Assets/
│       │   ├── _Project/
│       │   │   ├── Scenes/              # 시작·정원·음악방 장면
│       │   │   ├── Scripts/             # C# 게임 코드
│       │   │   │   ├── Core/            # 초기화와 전체 상태
│       │   │   │   ├── Player/          # 캐릭터 이동과 상호작용
│       │   │   │   ├── Camera/          # 시점과 카메라 추적
│       │   │   │   ├── Placement/       # 가구 배치·회전·검사
│       │   │   │   ├── World/           # 맵 전환·날씨·낮밤
│       │   │   │   ├── Objects/         # 오브젝트 정의와 동작
│       │   │   │   ├── Save/            # 저장 데이터와 복원
│       │   │   │   ├── Integration/     # 웹 연결
│       │   │   │   └── UI/              # 가구 목록과 편집 메뉴
│       │   │   ├── Prefabs/             # 재사용 오브젝트
│       │   │   ├── Art/                 # 모델·텍스처·재질·애니메이션
│       │   │   ├── Audio/               # 게임 효과음
│       │   │   └── Data/                # 가구와 게임 기본 설정
│       │   └── Plugins/
│       │       └── WebGL/
│       │           └── GardenBridge.jslib
│       ├── Packages/                    # Unity 패키지 설정
│       └── ProjectSettings/             # Unity 프로젝트 설정
├── web/
│   ├── bridge/                          # 공통 실행·이벤트 연결
│   ├── adapters/                        # 사이트별 API 연결
│   └── demo/                            # 단독 실행 예제 (현재 Phaser·React 보존)
├── contracts/                           # JSON 형식과 이벤트 명세
├── docs/                                # 아키텍처·API·배포 문서
├── builds/
│   └── web/                             # 웹 빌드 결과물, Git 제외
├── .gitignore
└── README.md
```

## 💾 Data Design

| 구분 | 주요 데이터 |
|---|---|
| 정원 | 정원 ID, 소유 회원 ID, 이름, 맵 ID, 날씨, 낮밤 설정, 수정일 |
| 가구 정의 | 가구 ID, 에셋 참조, 분류, 배치 크기 |
| 배치된 가구 | 배치 ID, 정원 ID, 가구 ID, X/Y/Z 좌표, Y축 회전값 |
| 캐릭터 상태 | 현재 맵, 위치, 바라보는 방향 |
| 데이터 버전 | 저장 형식 변경에 대비한 `schemaVersion` |

가구의 기본 정보와 개별 배치 정보를 분리하여 같은 가구를 여러 개 배치할 수 있도록 합니다. 배치 미리보기는 임시 상태로 처리하고, 확정된 배치만 저장합니다.

저장 대상 회원은 클라이언트가 전달한 회원 ID가 아닌 서버의 로그인 정보로 판단합니다.

## 🚀 Development Roadmap

| 단계 | 개발 내용 | 주요 기술 | 결과물 |
|---|---|---|---|
| 01 | 초기 설정·데이터 규칙 정의·에셋과 맵 제작 | Unity, C#, Blender, LibreSprite | 프로젝트 기반과 기본 정원 |
| 02 | 이동·카메라·충돌 및 초기 웹 실행 확인 | Unity, C#, Unity Web 빌드 | 브라우저에서 실행되는 기본 게임 |
| 03 | 가구 배치·회전·배치 검사와 임시 저장 | Unity, C#, JSON | 정원 편집 및 저장·복원 기능 |
| 04 | 웹 연결 및 음악 플레이어 연동 | JavaScript, .jslib, JSP | 음악과 게임이 연결된 웹페이지 |
| 05 | 회원별 데이터 조회·저장 및 권한 검증 | Spring Legacy, MyBatis, Oracle | 재접속해도 유지되는 정원 |
| 06 | 맵 전환·날씨·낮밤·오브젝트 상호작용 | Unity, Particle System, AudioSource | 환경 변화와 상호작용을 갖춘 정원 |
| 07 | 성능 점검·배포·다른 사이트 적용 검증 | Unity Profiler, 브라우저 개발자 도구 | 재사용 가능한 게임 모듈과 웹 서비스 |

## 🔧 Development Setup

현재 웹 예제는 저장소 루트에서 `pnpm install --frozen-lockfile` 후 `pnpm dev:demo`로 실행합니다. 검사는 `pnpm lint:demo`, 빌드는 `pnpm build:demo`입니다. 기존 예제 패키지는 `web/demo/packages`에 있습니다. 루트의 `package.json`, `pnpm-workspace.yaml`, `pnpm-lock.yaml`은 이 예제를 관리합니다.

Unity 폴더는 초기 골격입니다. 먼저 [프로젝트 초기화 안내](docs/project-structure.md)에 따라 Unity 프로젝트를 생성한 후 다음 절차를 진행합니다.

1. 저장소를 복제합니다.
2. `unity/WindyGarden/ProjectSettings/ProjectVersion.txt`에 기록된 Unity 버전을 설치합니다.
3. 해당 에디터의 웹 빌드 지원 모듈을 설치합니다.
4. Unity Hub에서 `unity/WindyGarden`을 기존 프로젝트로 추가합니다.
5. 패키지와 에셋 가져오기가 끝나면 시작 장면을 열어 실행합니다.
6. 웹 빌드는 `builds/web`에 출력하고 웹 서버를 통해 확인합니다.

기존 윈디 연동 시에는 별도로 음원 사이트 서버와 Oracle을 실행합니다. 구체적인 API와 배포 설정은 구현 단계에서 `docs`에 정리할 예정입니다.

## 🌱 Future Plans

- [ ] 기본 정원과 음악방 제작
- [ ] 캐릭터 이동·충돌·상호작용 구현
- [ ] 가구 배치 및 저장·불러오기 구현
- [ ] 기존 윈디의 음악 플레이어와 연결
- [ ] 사용자별 정원 데이터 저장
- [ ] 날씨·낮밤 효과와 성능 최적화
- [ ] 웹 연결 모듈의 재사용성 검증
- [ ] 포트폴리오·커뮤니티 등 다른 웹 서비스로 적용 범위 확장
