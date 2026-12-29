# AGENTS.md — Unity AR Foundation 실습 교재 작업 규칙 및 인수인계서

이 저장소는 C# 기초 문법과 Unity 기본 화면 조작만 아는 입문자를 대상으로, 복잡한 3D 공간 수학(행렬·쿼터니언 수식) 없이 **1. 환경 구축과 평면 트래킹(`project01`~`03`) → 2. 페이스 트래킹(`project04`~`05`) → 3. 이미지 트래킹(`project06`~`07`)** 을 단계별로 완성하는 3개 대단원 / 7강 한국어 AR Foundation 실습 교재입니다. ([pydantic_ai_textbook_kr](https://github.com/An0jin/pydantic_ai_textbook_kr), [pytorch_vision_textbook_kr](https://github.com/An0jin/pytorch_vision_textbook_kr) 스타일을 따릅니다.)

---

## 1. 절대 지켜야 할 집필 및 코드 규칙

### 대상 학습자 및 톤
- C# 기본 문법(변수, `if`, `foreach`, `class`, `MonoBehaviour` 의 `Start`/`Update`)과 Unity 에디터 기본 조작만 아는 입문자 기준, 친근한 존댓말, 일상 비유 중심.
- 특정 학교·기관 이름은 절대 넣지 않습니다.
- **복잡한 3D 수학 수식 전면 금지**: 동차좌표계 변환 행렬, 쿼터니언(`Quaternion`) 4원수 수식, 카메라 내부 파라미터(Intrinsic Matrix), SLAM 수식 등을 수식으로 설명하지 않습니다. 대신 직관적인 일상 비유 + Hierarchy/Inspector 표 + 실제 실행 결과로 설명합니다.

### 단계적 교수법: 코드 0줄 기초 체험 → 스크립트 제어 확장
- 새로운 트래킹(평면·오클루전, 페이스, 이미지)을 처음 배울 때는 먼저 **코드 0줄(Unity 기본 컴포넌트와 프리팹 연결만)** 으로 스마트폰에서 바로 동작하는 성공 경험을 줍니다. (예: 2강 코드 0줄 `AROcclusionManager`, 4강 코드 0줄 `ARFaceManager`, 6강 코드 0줄 `ARTrackedImageManager`)
- 그다음 강에서 `trackables` / `trackablesChanged` 와 역할별 C# 스크립트를 붙여 원하는 동작(캐릭터 이동·벽 충돌, 마스크 색상 변경, 마커 이름별 3D 모델·텍스트 분기)으로 확장합니다.

### 만능 클래스(God Class) 전면 금지 · 역할별 클래스 분리 원칙 (핵심!)
- 초보자용 교재라고 해서 `ARManager.cs` 하나에 배치·이동·삭제·색상 변경·UI 버튼 처리를 한꺼번에 몰아넣지 않습니다. 한 클래스에 다 넣으면 코드가 길어져 입문자가 읽다가 길을 잃습니다.
- 반드시 **1파일(`.cs`) = 1클래스 = 1가지 역할**로 작게 나누어 작성합니다 (각 클래스 20~50줄 내외 권장, 한 `.cs` 파일에 2개 이상의 `class` 정의 금지).
- **이 교재의 클래스 네이밍·분리 스타일**:
  - 추상적이고 거창한 이름 대신 `Player.cs`, `MoveButton.cs`, `DeleteButton.cs`, `ColorButton.cs` 처럼 누가 무엇을 하는지 바로 보이는 직관적인 역할별 클래스로 나누고 Inspector의 `[SerializeField]` (또는 버튼 이벤트)로 연결합니다.

### 구버전(Deprecated) Unity / AR Foundation API 전면 금지 (가장 중요!)
- 반드시 **Unity 6 LTS (URP) + AR Foundation 6.x** 최신 표준만 사용합니다.
- 필수 최신 API 매핑 (금지 ❌ → 표준 ⭕):
  - ❌ `ARSessionOrigin` 전면 금지 → ⭕ `XROrigin` (`using Unity.XR.CoreUtils;`, `XR > XR Origin (Mobile AR)`)
  - ❌ `planesChanged`, `trackedImagesChanged`, `facesChanged` 등 구버전 개별 이벤트 금지 → ⭕ 모든 매니저 공통 `trackablesChanged` 이벤트 (`ARTrackablesChangedEventArgs<ARPlane>`, `ARTrackablesChangedEventArgs<ARFace>`, `ARTrackablesChangedEventArgs<ARTrackedImage>`)
  - ❌ `FindObjectOfType<T>()` (Unity 6 Deprecated) 금지 → ⭕ Inspector `[SerializeField]` 드래그 연결 기본 사용 (부득이한 경우 `FindAnyObjectByType<T>()`)

### 안 가르친 API·범위 밖 심화 기능 끼워 넣기 금지
- 앞 단원에서 가르치지 않은 고급 C# 문법(복잡한 LINQ 체이닝, 리플렉션, 제네릭 공변성, 커스텀 에디터 스크립트, DI 프레임워크, 싱글톤 남발 등)을 몰래 끼워 넣지 않습니다.
- 사용자가 "어렵다 / 빼자 / 간단하게" 라고 한 요소는 즉시 제거합니다.
- **교재 범위 밖 제외 목록**: `ARAnchorManager` (`TryAddAnchorAsync` / 클라우드 앵커), Light Estimation 스크립팅, `ARMeshManager`, `ARHumanBodyManager`, 코드로 깊이 텍스처를 직접 파싱하는 고급 오클루전 등 합의되지 않은 기능은 추가하지 않습니다.

---

## 2. 기준 개발 환경 및 프로젝트 구조

- **기준 엔진 및 플랫폼**:
  - Unity 6 LTS (`6000.7.0f1`, URP — `ARBackgroundRendererFeature` 설정 필수)
  - AR Foundation 6.x (`com.unity.xr.arfoundation`) + Android 빌드 (ARCore, `com.unity.xr.arcore`) 중심
- **단원 프로젝트 명명 규칙**: `project01_setup` ~ `project07_multi_image_tracking`
- **`.gitignore` 주의**:
  - Unity 자동 생성 폴더(`Library/`, `Temp/`, `Logs/`, `Obj/`, `UserSettings/`, `Builds/`, `.utmp/`, `*.apk`, `*.aab`)와 외부 유료 에셋은 Git 추적에서 제외하고, 교재 원고(`.md`), 핵심 C# 스크립트(`.cs`), 라이선스가 깨끗한 실습용 마커 이미지·스크린샷만 포함합니다.

---

## 3. 현재 진행 상황 및 단원별 합의된 범위 (3개 대단원 / 7강)

### 1대단원: 환경 구축과 평면 트래킹 (3강 — 모두 완료)
1. **1강 `project01_setup` — 환경 구축 & AR 카메라 앱 (완료)**
   - `ARSession`, `XROrigin`, `ARCameraManager`, `ARBackgroundRendererFeature` (URP 검은 화면 방지), Android 빌드 파이프라인, 화면 캡처 · 전후면 카메라 전환.
2. **2강 `project02_plane_detection` — 평면 인식 & 오브젝트 배치 (완료)**
   - `ARPlaneManager`, `AR Default Plane`, `trackablesChanged`, `ARRaycastManager`, 바닥/벽 구분(`PlaneAlignment`), 코드 0줄 `AROcclusionManager`, `DeleteButton`.
3. **3강 `project03_plane_character` — 평면 위 캐릭터 이동 & 벽 충돌 (완료)**
   - `HorizontalUp` 바닥 조건 배치, 역할별 클래스 분리(`Player.cs`, `MoveButton.cs`, `DeleteButton.cs`), `Animator.SetBool` 애니메이션 전환, `SphereCast` 벽 충돌 정지, `Rigidbody` 중력 적용.

### 2대단원: 페이스 트래킹 (2강 — 모두 완료)
4. **4강 `project04_face_tracking` — 페이스 트래킹 기초 (코드 0줄) (완료)**
   - `ARFaceManager`, `AR Default Face` 프리팹화 및 연결, 전면 카메라 전환(`Facing Direction = User`)만으로 코드 0줄 얼굴 트래킹 완성.
5. **5강 `project05_face_filter` — 페이스 트래킹 스크립트 제어 (마스크 색 변경) (완료)**
   - `ARFaceManager.trackables`, `trackablesChanged`, `ColorButton.cs` 로 감지된 얼굴 마스크의 `Color` 를 버튼별 실시간 변경.

### 3대단원: 이미지 트래킹 (2강 — 집필 예정)
6. **6강 `project06_image_tracking` — 이미지 트래킹 기초 (코드 0줄) (예정)**
   - `XRReferenceImageLibrary` 에 마커 이미지 등록(`Specify Size` 실물 크기 입력 주의점 포함), `ARTrackedImageManager` 의 `Serialized Library` 와 `Tracked Image Prefab` 연결만으로 코드 0줄 단일 3D 프리팹 자동 표시 완성.
   - *(주의: 전면 카메라였던 4~5강과 달리 `ARCameraManager` 의 `Facing Direction = World` 후면 카메라 확인 필수 안내!)*
7. **7강 `project07_multi_image_tracking` — 다중 이미지 트래킹 스크립트 제어 (예정)**
   - 여러 마커가 등록된 `XRReferenceImageLibrary` + `ARTrackedImageManager.trackablesChanged` (`ARTrackablesChangedEventArgs<ARTrackedImage>`) 활용.
   - `trackedImage.referenceImage.name` 및 `trackingState` 에 따라 마커 이름별로 서로 다른 3D 모델을 표시하고 화면 안내 텍스트(UI)를 출력하는 기능을 1파일 = 1클래스 = 1역할 원칙으로 깔끔하게 분리해 구현.

---

## 4. 단원별 원고(`.md`) 표준 구성 템플릿

PPT 없이 교재 문서만으로 수업과 실습이 완결되도록 아래 순서를 따릅니다.

1. **제목 & 이번 시간 학습 목표**: 끝내면 할 수 있게 되는 것 3가지 이내
2. **핵심 개념 (일상 비유 + Mermaid 다이어그램)**: 컴포넌트와 클래스 간 연결 흐름 시각화
3. **Unity 에디터 세팅 표 (Hierarchy & Inspector)**: 어떤 오브젝트에 어떤 컴포넌트를 붙이고 어떤 슬롯을 드래그해 연결하는지 한눈에 보이는 표로 정리
4. **역할별로 분리된 C# 스크립트 (`*.cs`)**: 코드 0줄 단원(4강, 6강)은 생략하고 에디터 세팅과 원리에 집중! 스크립트가 있는 단원은 1파일 = 1클래스 = 1역할 준수 및 이벤트 구독·해제(`AddListener` / `RemoveListener` 또는 `+=` / `-=`, `OnEnable` / `OnDisable` 또는 `Start` / `OnDestroy`) 짝 맞추기 필수
5. **실기기(Android) 실행 확인 & 단골 실수 체크**: 검은 화면, 전·후면 카메라 방향(`World` vs `User`), `[SerializeField]` 미연결 에러 등 점검
6. **미니 미션 (`<details>` 접기 정답 포함) & 다음 시간 예고**

---

## 5. 작업 완료 전 필수 검증 체크리스트

원고(`.md`)나 C# 스크립트(`.cs`)를 작성·수정한 뒤에는 반드시 아래 4가지를 확인합니다.

1. **구버전 API · 클래스 분리 · 이벤트 해제 검사**:
   - 모든 `.cs` 파일에 `ARSessionOrigin`, `planesChanged`, `trackedImagesChanged`, `facesChanged`, `anchorsChanged`, `FindObjectOfType` 가 0건인지 확인합니다.
   - 단일 클래스 비대화 검사: 한 `.cs` 파일에 클래스가 1개뿐인지, 한 클래스에 여러 역할이 뒤섞이지 않았는지 확인합니다.
   - `trackablesChanged` 이벤트를 구독(`AddListener` / `+=`)했다면 반드시 대응 라이프사이클(`OnDisable` / `OnDestroy`)에서 해제(`RemoveListener` / `-=`)했는지 확인합니다.
2. **Mermaid 다이어그램 검증**:
   - `https://mermaid.ink/svg/...` URL을 쓰는 경우 HTTP 200 응답, `<svg` 포함 여부, `"Syntax error"` 미포함을 확인합니다.
   - 화살표/노드 라벨에 `1.` 나 `*` 또는 따옴표 없는 괄호 `id[XR Origin (Mobile AR)]` 를 쓰면 문법 오류가 나므로 반드시 `id["XR Origin (Mobile AR)"]`, `"1단계: ..."` 처럼 작성합니다.
3. **VS Code Markdown 볼드 버그 검사**:
   - 모든 `.md` 파일에서 아래 정규식 매치가 0건이어야 합니다.
   ```python
   import re
   pattern = re.compile(r'.{0,10}[`\'")\]?!]\*\*[가-힣]')
   ```
   - 예: 볼드 닫힘 `**` 바로 뒤에 공백 없이 한글 조사(은/는/을/를)를 붙이지 않고, **`XROrigin`** 은 처럼 반드시 공백을 한 칸 띄웁니다.
4. **문서 링크 동기화**:
   - 단원 상태(예정 → 완료)나 파일명이 바뀌면 `README.md` 와 `AGENTS.md` (및 `CURRICULUM.md` 가 있다면 해당 목차)의 상대 링크와 완료 상태를 함께 맞춥니다.
