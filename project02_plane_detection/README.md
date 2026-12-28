# 프로젝트 2: 평면 인식(`ARPlaneManager`) 및 AR Raycast 오브젝트 배치

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 현실 바닥·벽면을 인식해 반투명 메시로 시각화하고, **화면 터치(또는 에디터 마우스 클릭) 위치에 3D 오브젝트를 배치**하는 실전 AR 앱을 만든다.

---

## 1. 학습 목표
- `ARPlaneManager`의 `Detection Mode`와 `Plane Prefab` 동작 원리를 이해한다.
- AR Foundation 6의 통합 이벤트 **`trackablesChanged`**로 평면 생성·갱신·삭제를 추적한다.
- `ARRaycastManager.Raycast()`와 `TrackableType.PlaneWithinPolygon`을 사용해 현실 평면 위의 정확한 3D 좌표(`Pose`)를 계산한다.
- UI 버튼 터치와 3D 공간 터치가 겹치지 않도록 `EventSystem.current.IsPointerOverGameObject()`로 입력을 분리한다.

---

## 2. 핵심 AR Foundation 컴포넌트 및 API 개념

### 2.1 `ARPlaneManager`
- **역할**: 카메라 영상에서 평평한 표면(바닥, 테이블, 벽면)을 탐지하고, 각 평면마다 `Plane Prefab` 인스턴스(`ARPlane` 컴포넌트 포함)를 자동 생성·갱신·삭제한다.
- **`XROrigin` 오브젝트에 부착**해서 사용한다.
- **주요 설정**:
  - `Plane Prefab`: 인식된 평면을 화면에 그려줄 프리팹 (`ARPlane` + `ARPlaneMeshVisualizer` + `MeshFilter` + `MeshRenderer` + `LineRenderer`)
  - `Detection Mode`: 어떤 방향의 평면을 찾을지 지정

| `Detection Mode` 값 | 설명 |
|---|---|
| `Nothing` | 평면 인식 비활성화 |
| `Horizontal` | 바닥·책상 등 수평 평면만 인식 |
| `Vertical` | 벽면 등 수직 평면만 인식 |
| `Everything` | 수평·수직 평면 모두 인식 |

### 2.2 `trackablesChanged` 이벤트 (AR Foundation 6 표준)
- 구버전(AR Foundation 4.x)의 `planesChanged` 이벤트는 Unity 6에서 폐기되었고, **`planeManager.trackablesChanged`**로 통합되었다.
- 전달되는 `ARTrackablesChangedEventArgs<ARPlane>`는 3가지 목록을 제공한다.
  - `args.added`: 이번 프레임에 새로 인식된 평면 목록
  - `args.updated`: 크기나 경계가 확장·수정된 평면 목록
  - `args.removed`: 병합되거나 사라진 평면 목록

### 2.3 `ARRaycastManager`와 `TrackableType`
- **역할**: 일반 물리 `Physics.Raycast`(Collider 필요)와 달리, **AR 서브시스템이 추적 중인 현실 평면·특징점을 대상으로 광선(Ray) 교차 검사**를 수행한다.
- **`XROrigin` 오브젝트에 부착**해서 사용한다.
- **`TrackableType.PlaneWithinPolygon`**:
  - `PlaneWithinInfinity`(무한 평면)를 쓰면 바닥이 없는 허공까지 배치되어 버린다.
  - **`PlaneWithinPolygon`**을 써야 실제로 인식된 평면 경계(다각형) 안쪽을 터치했을 때만 오브젝트가 배치된다.

### 2.4 `Pointer.current`와 `IsPointerOverGameObject()`
- **New Input System (`UnityEngine.InputSystem`)**의 `Pointer.current`는 **모바일 터치와 PC 에디터 마우스 클릭을 하나의 코드로 처리**한다.
- UI 버튼(`HIDE PLANES`, `CLEAR`)을 눌렀을 때 버튼 뒤의 바닥에 오브젝트가 같이 배치되는 버그를 막기 위해 `EventSystem.current.IsPointerOverGameObject()`로 UI 위 터치를 먼저 걸러낸다.

### 2.5 바닥 / 벽면 판정 (`ARPlane.alignment`)
- 인식된 각 `ARPlane`은 **`plane.alignment`** (`PlaneAlignment`) 프로퍼티로 평면의 방향을 자동으로 알려준다.

| `PlaneAlignment` 값 | 의미 | 판정 용도 |
|---|---|---|
| `HorizontalUp` | 위쪽을 향한 수평면 | **바닥, 책상, 테이블** |
| `HorizontalDown` | 아래쪽을 향한 수평면 | **천장** |
| `Vertical` | 수직면 | **벽면, 문, 칠판** |

### 2.6 환경 오클루전 (`AROcclusionManager` — 코드 0줄)
- 현실 물체(손, 가구, 벽 등)가 가상 오브젝트 앞을 가릴 때 가상 오브젝트를 자연스럽게 숨겨주는 기능이다.
- 별도 C# 코드 없이 **`XR Origin > Camera Offset > Main Camera`**에 **`AR Occlusion Manager`** 컴포넌트를 추가하고 아래 2개 옵션만 설정하면 동작한다.
  - **`Environment Depth Mode`**: `Medium` (성능과 깊이 품질 균형)
  - **`Occlusion Preference Mode`**: `Prefer Environment Occlusion`
- *(주의: Android 기기 중 ARCore Depth API를 지원하지 않는 구형·보급형 모델에서는 오클루전이 생략되며, 불투명(`Opaque`) 머티리얼 오브젝트에서만 기본 동작한다.)*

![Main Camera Inspector — AR Occlusion Manager 설정](images/06_occlusion_manager_inspector_annotated.png)

---

## 3. 씬 및 프리팹 구성

씬 경로: `Assets/Scenes/PlaneDetectionScene.unity`

### 3.1 프리팹 구성 (`Assets/Prefabs/`)
1. **`AR Default Plane.prefab`** *(Unity 공식 기본 평면 프리팹 활용 — 컴포넌트 6개를 수동 추가할 필요 없음)*:
   - Hierarchy 우클릭 → **`XR > AR Default Plane`** 클릭
     - `ARPlane`, `ARPlaneMeshVisualizer`, `MeshCollider`, `MeshFilter`, `MeshRenderer`, `LineRenderer`가 기본 세팅된 상태로 생성된다.
   - 생성된 `AR Default Plane` 오브젝트를 Project 창 `Assets/Prefabs/` 폴더로 드래그해 **프리팹화**한다.
   - **주의**: 씬(Hierarchy)에 남아 있는 `AR Default Plane` 원본 오브젝트는 **반드시 삭제**한다. *(런타임에 `ARPlaneManager`가 인식된 평면마다 프리팹을 동적 생성해야 하므로 씬에 미리 두면 안 된다.)*
   - *(선택)* 기본 노란색 반투명 평면 색상을 바꾸고 싶다면 `AR Default Plane.prefab`의 `MeshRenderer > Materials`만 커스텀 반투명 머티리얼(`ARPlaneMat.mat`)로 교체하면 된다.
2. **`PlacedObject.prefab`**:
   - 바닥 위에 올려둘 3D 큐브(`Scale: 0.15, 0.15, 0.15`, 바닥면이 피벗에 맞도록 자식 메쉬 `Y = 0.075` 오프셋 적용 — 절반이 바닥에 파묻히는 문제 방지)

### 3.2 Hierarchy 구성
1. `AR Session` (`XR > AR Session`)
2. `XR Origin (Mobile AR)` (`XR > XR Origin (Mobile AR)`)
   - `ARPlaneManager` 추가 → `Plane Prefab`에 **`AR Default Plane.prefab`** 연결, `Detection Mode = Everything`
   - `ARRaycastManager` 추가
3. `PlacementUICanvas` (`1080 x 1920`, Scale With Screen Size)
   - 상단 `StatusPanel / StatusText`: 인식된 평면 수 및 배치된 오브젝트 수 실시간 표시
   - 하단 좌측 `TogglePlanesButton`: 평면 표시 On/Off 전환
   - 하단 우측 `ClearObjectsButton`: 배치된 오브젝트 일괄 삭제
4. `ARPlacementApp` 오브젝트에 SRP 3개 스크립트(`ARPlaneVisibilityController`, `ARObjectPlacer`, `ARPlacementUIController`) 부착 및 참조 연결

![씬 Hierarchy 구성](images/01_plane_scene_hierarchy.png)

![XR Origin Inspector — ARPlaneManager에 AR Default Plane 연결](images/03_xr_origin_inspector_annotated.jpg)

![Game View UI 레이아웃](images/02_plane_game_view.png)

---

## 4. 핵심 스크립트 구조 (단일 책임 원칙, SRP)

| 스크립트 | 책임 | 의존 대상 |
|---|---|---|
| `Assets/Scripts/ARPlaneVisibilityController.cs` | `trackablesChanged` 수신, 평면 개수 제공, 평면 표시 On/Off 토글 | `ARPlaneManager` |
| `Assets/Scripts/ARObjectPlacer.cs` | 터치/클릭 입력 → `ARRaycastManager.Raycast` → 프리팹 생성 및 일괄 삭제 | `ARRaycastManager`, `InputSystem`, `EventSystem` |
| `Assets/Scripts/ARPlacementUIController.cs` | 버튼 클릭 처리 및 상태 텍스트 갱신 | UI 컴포넌트, 위 2개 컨트롤러 |

### 4.1 `ARPlaneVisibilityController.cs`

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 인식된 평면의 표시 여부(On/Off)와 바닥(Floor)/벽면(Wall) 판정 개수를 관리한다.
    /// 평면이 변경될 때(trackablesChanged)만 개수를 다시 세어 매 프레임 순회를 방지한다.
    /// </summary>
    public class ARPlaneVisibilityController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        public bool IsPlaneVisible { get; private set; } = true;
        public int FloorCount { get; private set; }
        public int WallCount { get; private set; }

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            RecalculatePlaneCounts();
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        // 평면이 추가·수정·삭제될 때만 호출된다.
        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
            {
                args.added[i].gameObject.SetActive(IsPlaneVisible);
            }

            RecalculatePlaneCounts();
        }

        public bool TogglePlaneVisibility()
        {
            IsPlaneVisible = !IsPlaneVisible;

            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(IsPlaneVisible);
            }

            return IsPlaneVisible;
        }

        // 바닥(HorizontalUp)과 벽면(Vertical) 개수를 이벤트 시점에만 갱신한다.
        private void RecalculatePlaneCounts()
        {
            int floors = 0;
            int walls = 0;

            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp)
                {
                    floors++;
                }
                else if (plane.alignment == PlaneAlignment.Vertical)
                {
                    walls++;
                }
            }

            FloorCount = floors;
            WallCount = walls;
        }
    }
}
```

### 4.2 `ARObjectPlacer.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 화면 터치(또는 마우스 클릭) 위치로 AR Raycast를 쏴서 인식된 평면 위에 3D 오브젝트를 배치한다.
    /// </summary>
    public class ARObjectPlacer : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;

        private readonly List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawnedObjects = new List<GameObject>();

        public int PlacedCount
        {
            get { return spawnedObjects.Count; }
        }

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }

            // 모바일 실기기 터치 ID까지 고려해 UI 버튼 위 터치를 정확히 차단한다.
            if (IsPointerOverUI())
            {
                return;
            }

            Vector2 touchPosition = pointer.position.ReadValue();
            TryPlaceObject(touchPosition);
        }

        private bool IsPointerOverUI()
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            // Android/iOS 터치스크린에서는 primaryTouch의 touchId를 넘겨야 UI 뒤 바닥 터치를 막을 수 있다.
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                int touchId = Touchscreen.current.primaryTouch.touchId.ReadValue();
                return EventSystem.current.IsPointerOverGameObject(touchId);
            }

            return EventSystem.current.IsPointerOverGameObject();
        }

        private void TryPlaceObject(Vector2 screenPosition)
        {
            bool hit = raycastManager.Raycast(screenPosition, raycastHits, TrackableType.PlaneWithinPolygon);
            if (!hit)
            {
                return;
            }

            Pose hitPose = raycastHits[0].pose;
            GameObject created = Instantiate(objectPrefab, hitPose.position, hitPose.rotation);
            spawnedObjects.Add(created);
        }

        public void ClearAllPlacedObjects()
        {
            for (int i = 0; i < spawnedObjects.Count; i++)
            {
                if (spawnedObjects[i] != null)
                {
                    Destroy(spawnedObjects[i]);
                }
            }

            spawnedObjects.Clear();
        }
    }
}
```

### 4.3 `ARPlacementUIController.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 평면 표시 토글 버튼, 배치 초기화 버튼, 상태 텍스트 UI만 담당한다.
    /// 수치가 변했을 때만 텍스트를 갱신해 매 프레임 문자열 GC 할당을 방지한다.
    /// </summary>
    public class ARPlacementUIController : MonoBehaviour
    {
        [Header("Controllers")]
        [SerializeField] private ARPlaneVisibilityController planeVisibilityController;
        [SerializeField] private ARObjectPlacer objectPlacer;

        [Header("UI References")]
        [SerializeField] private Button togglePlanesButton;
        [SerializeField] private Text togglePlanesButtonText;
        [SerializeField] private Button clearObjectsButton;
        [SerializeField] private Text statusText;

        private int lastFloorCount = -1;
        private int lastWallCount = -1;
        private int lastPlacedCount = -1;

        private void Start()
        {
            togglePlanesButton.onClick.AddListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.AddListener(OnClickClearObjects);
            UpdateButtonLabel(planeVisibilityController.IsPlaneVisible);
        }

        private void OnDestroy()
        {
            togglePlanesButton.onClick.RemoveListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.RemoveListener(OnClickClearObjects);
        }

        private void Update()
        {
            int floors = planeVisibilityController.FloorCount;
            int walls = planeVisibilityController.WallCount;
            int placed = objectPlacer.PlacedCount;

            // 값이 바뀐 프레임에만 문자열을 새로 만들어 GC 낭비를 막는다.
            if (floors != lastFloorCount || walls != lastWallCount || placed != lastPlacedCount)
            {
                lastFloorCount = floors;
                lastWallCount = walls;
                lastPlacedCount = placed;
                statusText.text = "Floor: " + floors + " | Wall: " + walls + " | Placed: " + placed;
            }
        }

        public void OnClickTogglePlanes()
        {
            bool visible = planeVisibilityController.TogglePlaneVisibility();
            UpdateButtonLabel(visible);
        }

        public void OnClickClearObjects()
        {
            objectPlacer.ClearAllPlacedObjects();
        }

        private void UpdateButtonLabel(bool visible)
        {
            if (visible)
            {
                togglePlanesButtonText.text = "HIDE PLANES";
            }
            else
            {
                togglePlanesButtonText.text = "SHOW PLANES";
            }
        }
    }
}
```

---

## 5. 테스트 방법 (XR Simulation)
1. `Assets/Scenes/PlaneDetectionScene.unity`를 열고 **Play(▶)** 실행
2. **주의**: XR Simulation의 `SimulationEnvironmentScanner`는 카메라가 **0.025m 이상 이동하거나 4도 이상 회전해야** 스캔을 시작한다. Play 직후 정지 상태에서는 `Planes: 0`이 정상이다.
3. Game View 안을 클릭해 포커스를 맞춘 뒤 **마우스 우클릭을 누른 채 바닥을 바라보며 `W/A/S/D`로 살짝 이동**하면, 기본 노란색 반투명 평면(`AR Default Plane`)이 생성되고 상단 `Planes` 수치가 증가한다.
4. 인식된 평면 위를 **좌클릭**하면 큐브가 평면 위에 정확히 배치되고 `Placed` 수치가 증가한다.
5. `HIDE PLANES`로 평면 메시를 숨기고, `CLEAR`로 배치된 큐브를 일괄 삭제할 수 있다.

![XR Simulation 평면 인식 실행 화면](images/04_plane_detected_runtime.png)

![AR Raycast로 평면 위 오브젝트 배치 완료 화면](images/05_object_placed_runtime.png)
