# 프로젝트 구조와 전환 상태

- `unity/WindyGarden`: Unity 6000.5.3f1의 Universal 3D(URP) 템플릿을 병합한 프로젝트입니다. 기존 `_Project` 코드와 WebGL 브리지 파일을 보존했으며, 게임 기능은 아직 구현 전입니다.
- `web/bridge`: Unity 실행과 공통 이벤트 전달 모듈을 구현할 위치입니다.
- `web/adapters`: 사이트별 로그인·저장·음악 API 연결을 구현할 위치입니다.
- `web/demo`: 기존 Phaser·React 예제를 보존했습니다. 향후 Unity 단독 실행 예제로 전환합니다.
- `web/demo/packages`: 기존 `pixel-world-engine`, `react-pixel-world` 패키지를 보존했습니다. Unity 공통 모듈이 아닙니다.
- `contracts`: 저장 JSON 형식과 웹·Unity 이벤트 명세를 정의할 위치입니다. 아직 계약은 없습니다.
- `docs`: 아키텍처·API·배포 문서를 관리합니다.
- `builds/web`: Unity 웹 빌드 출력 위치입니다. Git에서 제외하며 클론 후 빌드할 때 생성합니다.

빈 소스 폴더는 `.gitkeep`으로 Git에 유지합니다. Unity의 `.meta` 파일은 에디터가 생성한 후 함께 커밋합니다.

## Unity 프로젝트 열기

1. Unity Hub에서 `ProjectSettings/ProjectVersion.txt`에 기록된 Unity 6000.5.3f1 에디터를 준비합니다.
2. 프로젝트 추가 메뉴에서 이 저장소의 `unity/WindyGarden` 폴더를 선택합니다.
3. 프로젝트를 열고 최초 패키지 복원과 에셋 가져오기가 끝날 때까지 기다립니다. `Library`는 자동 생성됩니다.
4. `Assets/Scenes/SampleScene.unity`를 열어 템플릿 씬을 확인합니다. 실제 게임 씬은 `Assets/_Project/Scenes`에 만듭니다.
5. 에디터가 기존 `_Project` 파일에 생성한 `.meta` 파일은 함께 커밋합니다.

임시 프로젝트 `WindyGardenSetup`에서 `Assets`, `Packages`, `ProjectSettings`만 복사했습니다. 앞으로는 저장소 안의 `unity/WindyGarden`을 개발 대상으로 사용합니다. 병합 후 Unity Editor에서의 실행 검증은 별도로 필요합니다.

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
