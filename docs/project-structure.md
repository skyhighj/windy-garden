# 프로젝트 구조와 전환 상태

- `unity/WindyGarden`: Unity 게임 소스용 폴더 골격입니다. 아직 실행 가능한 Unity 프로젝트가 아닙니다.
- `web/bridge`: Unity 실행과 공통 이벤트 전달 모듈을 구현할 위치입니다.
- `web/adapters`: 사이트별 로그인·저장·음악 API 연결을 구현할 위치입니다.
- `web/demo`: 기존 Phaser·React 예제를 보존했습니다. 향후 Unity 단독 실행 예제로 전환합니다.
- `web/demo/packages`: 기존 `pixel-world-engine`, `react-pixel-world` 패키지를 보존했습니다. Unity 공통 모듈이 아닙니다.
- `contracts`: 저장 JSON 형식과 웹·Unity 이벤트 명세를 정의할 위치입니다. 아직 계약은 없습니다.
- `docs`: 아키텍처·API·배포 문서를 관리합니다.
- `builds/web`: Unity 웹 빌드 출력 위치입니다. Git에서 제외하며 클론 후 빌드할 때 생성합니다.

빈 소스 폴더는 `.gitkeep`으로 Git에 유지합니다. Unity의 `.meta` 파일은 에디터가 생성한 후 함께 커밋합니다.

## Unity 프로젝트 초기화

1. 팀에서 사용할 Unity 버전과 렌더링 템플릿을 정합니다.
2. Unity Hub에서 임시 경로에 새 프로젝트를 생성합니다.
3. 생성된 `Assets`, `Packages`, `ProjectSettings`를 `unity/WindyGarden`에 병합합니다. 기존 `_Project`와 `Plugins/WebGL/GardenBridge.jslib`는 보존합니다.
4. Unity Hub에서 `unity/WindyGarden`을 열고 `_Project/Scenes`에 시작·정원·음악방 장면을 만듭니다.
5. 생성된 `ProjectSettings/ProjectVersion.txt`, 패키지 설정 및 `.meta` 파일을 커밋합니다.

`GardenBridge.jslib`는 빈 라이브러리 자리표시자입니다. 웹 연결 기능은 아직 구현되지 않았습니다.

## 기존 웹 예제 실행

저장소 루트에서 실행합니다.

```sh
pnpm install --frozen-lockfile
pnpm dev:demo
pnpm lint:demo
pnpm build:demo
```

기존 `dev:music`, `lint:music`, `build:music` 명령도 사용할 수 있습니다. 웹 예제 빌드는 `web/demo/dist`에 생성되며 Unity 빌드 출력인 `builds/web`과 구분합니다.
