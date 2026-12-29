# Unity 6 AR Foundation 실습 교재 (한국어)

C# 기초 문법을 아는 학습자(입문자·학생·모바일/앱 개발자)를 위한 **Unity 6 (`6000.7.0f1`) + AR Foundation `6.7.1` 실전 AR 앱 실습 교재**입니다.
별도의 PPT 없이 각 프로젝트 폴더의 `README.md` 안에 개념 설명, 클릭 위치가 표시된 에디터 캡처, 짧은 코드, 실습 미션이 모두 포함되어 있습니다.

- **대상 학습자**: C# 기초(변수, 조건문, 반복문, 클래스, `MonoBehaviour`)를 아는 입문자 · 학생 · 앱 개발자
- **실습 환경**: Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` + Google ARCore XR Plugin `6.7.1` (PC 에디터 **XR Simulation** + Android 실기기)
- **핵심 특징**:
  - **Unity 6 최신 표준만 사용**: 구버전 API(`ARSessionOrigin`, `planesChanged`, `Input.GetTouch`) 배제 → `XROrigin`, `trackablesChanged`, New Input System(`Pointer.current`) 적용
  - **노코드 우선 + 짧은 코드**: 컴포넌트·Inspector만으로 되는 기능(오클루전, 기본 평면, 페이스 메시 등)은 코드 0줄로 처리하고, 필요한 코드만 파일당 70~100줄 이내로 단순 작성
  - **독립 프로젝트 구조**: 필요한 주차 폴더만 Unity Hub에서 열어 바로 실행 (`Library/` 중복 로딩 방지)

---

## 전체 목차 (3개 대단원 / 15강)

### 1. AR 기초와 공간 인식 · 배치 (5강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 1 | [1. 환경 구축 & AR 카메라 앱](project01_setup/README.md) | `ARSession`, `XROrigin`, `ARCameraManager`, `ARBackgroundRendererFeature`, Android 빌드, 캡처·전후면 전환 | 완료 |
| 2 | [2. 평면 인식 & 오브젝트 배치](project02_plane_detection/README.md) | `ARPlaneManager`, `AR Default Plane`, `trackablesChanged`, `ARRaycastManager`, `PlaneAlignment`, `AROcclusionManager` | 완료 |
| 3 | [3. 평면 위 캐릭터 이동 & 벽 충돌](project03_plane_character/README.md) | `HorizontalUp` 바닥 조건 배치, `Player.cs`, `Animator.SetBool`, `SphereCast` 벽 충돌 정지, `Rigidbody` 중력 낙하 | 완료 |
| 4 | [4. AR 거리 측정 앱 (AR Ruler)](project04_ar_ruler/README.md) | `ARRaycastManager` 복습, `LineRenderer`, `Vector3.Distance`, AR 실제 1m 축척 | 완료 |
| 5 | 5. 공간 앵커 (`ARAnchorManager`) | `ARAnchor`, `TryAddAnchorAsync`, 드리프트 보정, 평면 부착 vs 자유 앵커 | 예정 |

### 2. 마커 · 얼굴 · 현실감 합성 (6강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 6 | 6. 이미지 트래킹 (AR 도슨트·전시) | `ARTrackedImageManager`, `XRReferenceImageLibrary`, 다중 이미지별 프리팹 매핑 | 예정 |
| 7 | 7. 페이스 트래킹 (AR 필터·마스크) | `ARFaceManager`, `AR Default Face`, 전면 카메라(`User`), 머티리얼 필터 | 예정 |
| 8 | 8. 중간 종합 실습 (AR 인테리어 앱) | 평면 배치 + 앵커 고정 + UI 카탈로그 선택 + 삭제/초기화 | 예정 |
| 9 | 9. 실시간 조명 추정 & 그림자 | `ARCameraManager.frameReceived`, `ARLightEstimationData`, 광원·색온도 동기화 | 예정 |
| 10 | 10. 깊이 오클루전 심화 | `AROcclusionManager`, Environment Depth vs Human Segmentation, URP 셰이더 제약 | 예정 |
| 11 | 11. 환경 프로브 & PBR 반사 | `AREnvironmentProbeManager`, 자동 Cubemap, 금속/유리 재질 합성 | 예정 |

### 3. 인터랙션 · 비전 연동 · 최적화 배포 (4강)

| 강 | 단원명 | 핵심 키워드 | 상태 |
| :-: | :--- | :--- | :-: |
| 12 | 12. XR Interaction Toolkit (XRI) | `XRGrabInteractable`, 터치 드래그·회전·핀치 스케일 (노코드 인터랙션) | 예정 |
| 13 | 13. 카메라 CPU 이미지 & 비전 기초 | `TryAcquireLatestCpuImage`, `XRCpuImage.ConvertAsync`, 프레임 분석 | 예정 |
| 14 | 14. 모바일 성능 프로파일링 & 예외 처리 | `NotTrackingReason` UX, 발열·드로우콜·GC 최적화 | 예정 |
| 15 | 15. 최종 종합 프로젝트 & 배포 | 멀티 기능 통합 앱 아키텍처, Build Profiles, 릴리즈 서명 체크리스트 | 예정 |
