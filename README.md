# Unity 6 AR Foundation 실습 교재 (한국어)

C# 기초 문법을 아는 학습자(입문자·학생·모바일/앱 개발자)를 위한 **Unity 6 (`6000.7.0f1`) + AR Foundation `6.7.1` 실전 AR 앱 실습 교재**입니다.
별도의 PPT 없이 각 프로젝트 폴더의 `README.md` 안에 개념 설명, 클릭 위치가 표시된 에디터 캡처, 짧은 코드, 실습 방법이 모두 포함되어 있습니다.

- **대상 학습자**: C# 기초(변수, 조건문, 반복문, 클래스, `MonoBehaviour`)와 **Unity 기본 화면 조작(오브젝트·프리팹·UI 버튼 생성)** 을 한 번 이상 해본 입문자 · 학생 · 앱 개발자
- **실습 환경**: Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` + Google ARCore XR Plugin `6.7.1` (PC 에디터 **XR Simulation** + Android 실기기)
- **핵심 특징**:
  - **3대 핵심 트래킹 집중**: 평면(바닥/벽) · 페이스(얼굴) · 이미지(마커) 트래킹에 집중한 실용 커리큘럼
  - **Unity 6 최신 표준만 사용**: 구버전 API(`ARSessionOrigin`, `planesChanged`, `Input.GetTouch`) 배제 → `XROrigin`, `trackablesChanged`, New Input System(`Pointer.current`) 적용
  - **노코드 우선 + 짧은 코드**: 컴포넌트·Inspector만으로 되는 기능(오클루전, 기본 평면, 기본 얼굴 메시 등)은 코드 0줄로 처리하고, 필요한 코드만 파일당 70~100줄 이내로 단순 작성
  - **독립 프로젝트 구조**: 필요한 주차 폴더만 Unity Hub에서 열어 바로 실행 (`Library/` 중복 로딩 방지)

---

## 전체 목차 (3개 대단원 / 7강)

### 1. 환경 구축과 평면 트래킹 (3강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 1 | [1. 환경 구축 & 전/후면 AR 카메라 앱](project01_setup/README.md) | `ARSession`, `XROrigin`, `ARCameraManager`, `ARBackgroundRendererFeature`, Android 빌드, `CameraSwitcher.cs` | 완료 |
| 2 | [2. 평면 인식 & 오브젝트 배치](project02_plane_detection/README.md) | `ARPlaneManager`, `AR Default Plane`, `trackablesChanged`, `ARRaycastManager`, `event Action`, `AROcclusionManager` | 완료 |
| 3 | [3. 평면 위 캐릭터 이동 & 벽 충돌](project03_plane_character/README.md) | `HorizontalUp` 바닥 조건 배치, `Player.cs`, `Animator.SetBool`, `SphereCast` 벽 충돌 정지, `Rigidbody` 중력 낙하 | 완료 |

### 2. 페이스 트래킹 (2강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 4 | [4. 페이스 트래킹 기초 (코드 0줄)](project04_face_tracking/README.md) | `ARFaceManager`, `AR Default Face` 프리팹화, 전면 카메라(`Facing Direction = User`) | 완료 |
| 5 | [5. 페이스 트래킹 스크립트 제어 (마스크 색 변경)](project05_face_filter/README.md) | `ARFaceManager.trackables`, `trackablesChanged`, `ColorButton.cs`로 얼굴 마스크 `Color` 실시간 변경 | 완료 |

### 3. 이미지 트래킹 (2강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 6 | 6. 이미지 트래킹 기초 (코드 0줄) | `ARTrackedImageManager`, `XRReferenceImageLibrary`, 마커 위 단일 3D 프리팹 표시 | 예정 |
| 7 | 7. 다중 이미지 트래킹 스크립트 제어 | `ARTrackedImageManager.trackablesChanged`, 마커 이름별 서로 다른 3D 모델·안내 텍스트 출력 | 예정 |
