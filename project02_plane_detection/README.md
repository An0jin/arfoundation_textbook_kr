# 프로젝트 2: 평면 인식(`ARPlaneManager`) 및 AR Raycast 오브젝트 배치

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 현실 바닥·벽면을 인식해 반투명 메시로 시각화하고, **화면 터치(또는 에디터 마우스 클릭) 위치에 3D 오브젝트를 배치**하는 실전 AR 앱을 만든다.

---

## 1. 학습 목표

- `ARPlaneManager`의 `Detection Mode`와 `Plane Prefab` 동작 원리를 이해한다.
- AR Foundation 6의 통합 이벤트 **`trackablesChanged`** 로 평면 생성·갱신·삭제를 추적한다.
- `ARRaycastManager.Raycast()`와 `TrackableType.PlaneWithinPolygon`을 사용해 현실 평면 위의 정확한 3D 좌표(`Pose`)를 계산한다.
- UI 버튼 터치와 3D 공간 터치가 겹치지 않도록 `EventSystem.current.IsPointerOverGameObject()`로 입력을 분리한다.
- C# **`event Action`** (`+=` 구독 / `-=` 해제)으로 `DeleteButton`과 `ARPlanePlacementApp`을 느슨하게 연결한다.

---

## 2. 핵심 AR Foundation 컴포넌트 및 API 개념

### 2.1 `ARPlaneManager`

- **역할**: 카메라 영상에서 평평한 표면(바닥, 테이블, 벽면)을 탐지하고, 각 평면마다 `Plane Prefab` 인스턴스(`ARPlane` 컴포넌트 포함)를 자동 생성·갱신·삭제한다.
- **`XROrigin` 오브젝트에 부착**해서 사용한다.
- **주요 설정**:
  - `Plane Prefab`: 인식된 평면을 화면에 그려줄 프리팹 (`ARPlane` + `ARPlaneMeshVisualizer` + `MeshFilter` + `MeshRenderer` + `LineRenderer`)
  - `Detection Mode`: 어떤 방향의 평면을 찾을지 지정

| `Detection Mode` 값 | 설명                           |
| --------------------- | ------------------------------ |
| `Nothing`           | 평면 인식 비활성화             |
| `Horizontal`        | 바닥·책상 등 수평 평면만 인식 |
| `Vertical`          | 벽면 등 수직 평면만 인식       |
| `Everything`        | 수평·수직 평면 모두 인식      |

### 2.2 `trackablesChanged` 이벤트 (AR Foundation 6 표준)

- 구버전(AR Foundation 4.x)의 `planesChanged` 이벤트는 Unity 6에서 폐기되었고, **`planeManager.trackablesChanged`** 로 통합되었다.
- 전달되는 `ARTrackablesChangedEventArgs<ARPlane>`는 3가지 목록을 제공한다.
  - `args.added`: 이번 프레임에 새로 인식된 평면 목록
  - `args.updated`: 크기나 경계가 확장·수정된 평면 목록
  - `args.removed`: 병합되거나 사라진 평면 목록

### 2.3 `ARRaycastManager`와 `TrackableType`

- **역할**: 일반 물리 `Physics.Raycast`(Collider 필요)와 달리, **AR 서브시스템이 추적 중인 현실 평면·특징점을 대상으로 광선(Ray) 교차 검사**를 수행한다.
- **`XROrigin` 오브젝트에 부착**해서 사용한다.
- **`TrackableType.PlaneWithinPolygon`**:
  - `PlaneWithinInfinity`(무한 평면)를 쓰면 바닥이 없는 허공까지 배치되어 버린다.
  - **`PlaneWithinPolygon`** 을 써야 실제로 인식된 평면 경계(다각형) 안쪽을 터치했을 때만 오브젝트가 배치된다.

### 2.4 `Pointer.current`와 `IsPointerOverGameObject()`

- **New Input System (`UnityEngine.InputSystem`)** 의 `Pointer.current`는 **모바일 터치와 PC 에디터 마우스 클릭을 하나의 코드로 처리**한다.
- UI 버튼(`HIDE PLANES`, `CLEAR`)을 눌렀을 때 버튼 뒤의 바닥에 오브젝트가 같이 배치되는 버그를 막기 위해 `EventSystem.current.IsPointerOverGameObject()`로 UI 위 터치를 먼저 걸러낸다.

### 2.5 바닥 / 벽면 판정 (`ARPlane.alignment`)

- 인식된 각 `ARPlane`은 **`plane.alignment`** (`PlaneAlignment`) 프로퍼티로 평면의 방향을 자동으로 알려준다.

| `PlaneAlignment` 값 | 의미                 | 판정 용도                    |
| --------------------- | -------------------- | ---------------------------- |
| `HorizontalUp`      | 위쪽을 향한 수평면   | **바닥, 책상, 테이블** |
| `HorizontalDown`    | 아래쪽을 향한 수평면 | **천장**               |
| `Vertical`          | 수직면               | **벽면, 문, 칠판**     |

### 2.6 환경 오클루전 (`AROcclusionManager` — 코드 0줄)

- 현실 물체(손, 가구, 벽 등)가 가상 오브젝트 앞을 가릴 때 가상 오브젝트를 자연스럽게 숨겨주는 기능이다.
- 별도 C# 코드 없이 **`XR Origin > Camera Offset > Main Camera`** 에 **`AR Occlusion Manager`** 컴포넌트를 추가하고 아래 2개 옵션만 설정하면 동작한다.
  - **`Environment Depth Mode`**: `Medium` (성능과 깊이 품질 균형)
  - **`Occlusion Preference Mode`**: `Prefer Environment Occlusion`
- *(주의: Android 기기 중 ARCore Depth API를 지원하지 않는 구형·보급형 모델에서는 오클루전이 생략되며, 불투명(`Opaque`) 머티리얼 오브젝트에서만 기본 동작한다.)*

![Main Camera Inspector — AR Occlusion Manager 설정](images/06_occlusion_manager_inspector_annotated.png)

### 2.7 C# 이벤트 (`event Action`)로 버튼과 매니저 분리하기
- **일상 비유 (유튜브 구독과 알림종)**:
  - `DeleteButton`은 유튜버처럼 *"삭제 버튼이 눌렸어요!"* 하고 **`OnClicked?.Invoke()`** 로 알림만 울린다. 누가 그 알림을 듣는지는 신경 쓰지 않는다.
  - `ARPlanePlacementApp`은 구독자처럼 **`OnEnable()`** 에서 **`deleteButton.OnClicked += ClearObjects;`** 로 구독해 두었다가, 알림이 오면 `ClearObjects()`를 자동 실행한다.
- **장점**: `DeleteButton.cs` 안에 `ARPlanePlacementApp`이라는 이름이 한 줄도 들어가지 않으므로, 다른 씬이나 프로젝트에서도 `DeleteButton`을 그대로 재사용할 수 있다.
- **필수 규칙 (`OnEnable` / `OnDisable` 짝 맞추기)**:
  - `OnEnable()`에서 `+=` (또는 `AddListener`)로 구독했다면, 반드시 **`OnDisable()`** 에서 `-=` (또는 `RemoveListener`)로 구독을 해제해야 한다. 해제하지 않으면 오브젝트가 꺼지거나 파괴된 뒤에도 호출이 남아 에러·메모리 누수가 발생한다.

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
4. `ARPlacementApp` 오브젝트에 단일 스크립트 **`ARPlanePlacementApp.cs`** 부착 및 참조 연결

![씬 Hierarchy 구성](images/01_plane_scene_hierarchy.png)

![XR Origin Inspector — ARPlaneManager에 AR Default Plane 연결](images/03_xr_origin_inspector_annotated.jpg)

![Game View UI 레이아웃](images/02_plane_game_view.png)

---

## 4. 클래스 구조 및 핵심 스크립트 (오브젝트 기준 2파일 구성)

![ARPlanePlacementApp 클래스 구조](https://mermaid.ink/svg/Zmxvd2NoYXJ0IExSCiAgICBUYXBbU2NyZWVuIFRhcF0gLS0-IEFwcFtBUlBsYW5lUGxhY2VtZW50QXBwXQogICAgRGVsW0NsZWFyQnV0dG9uIC0gRGVsZXRlQnV0dG9uLmNzXSAtLT58ZXZlbnQgQWN0aW9uIE9uQ2xpY2tlZHwgQXBwCiAgICBUb2dbVG9nZ2xlQnV0dG9uIE9uQ2xpY2tdIC0tPnxUb2dnbGVQbGFuZXN8IEFwcAogICAgQXBwIC0tPiBSYXlbQVJSYXljYXN0TWFuYWdlcl0KICAgIEFwcCAtLT58dHJhY2thYmxlc0NoYW5nZWR8IFBsYW5lW0FSUGxhbmVNYW5hZ2VyXQ)

### 4.1 `Assets/Scripts/DeleteButton.cs` (`ClearObjectsButton`에 부착 — 이벤트 발행)

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    public class DeleteButton : MonoBehaviour
    {
        // 버튼이 눌렸을 때 구독자들에게 알리는 이벤트
        public event Action OnClicked;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(HandleClick);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(); // 구독자가 있을 때만 이벤트 실행
        }
    }
}
```

### 4.2 `Assets/Scripts/ARPlanePlacementApp.cs` (`ARPlacementApp`에 부착 — 이벤트 구독)

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class ARPlanePlacementApp : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;
        [SerializeField] private DeleteButton deleteButton;
        [SerializeField] private Text statusText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawned = new List<GameObject>();
        private bool isPlaneVisible = true;
        private int floorCount;
        private int wallCount;

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            deleteButton.OnClicked += ClearObjects; // 삭제 버튼 이벤트 구독
            UpdateUI();
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
            deleteButton.OnClicked -= ClearObjects; // 비활성화 시 반드시 구독 해제
        }

        private void Update()
        {
            HandleTap();
        }

        private void HandleTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            Pose pose = hits[0].pose;
            spawned.Add(Instantiate(objectPrefab, pose.position, pose.rotation));
            UpdateUI();
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
                args.added[i].gameObject.SetActive(isPlaneVisible);

            floorCount = 0;
            wallCount = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp) floorCount++;
                else if (plane.alignment == PlaneAlignment.Vertical) wallCount++;
            }
            UpdateUI();
        }

        // TogglePlanesButton의 OnClick()에 연결
        public void TogglePlanes()
        {
            isPlaneVisible = !isPlaneVisible;
            foreach (ARPlane plane in planeManager.trackables)
                plane.gameObject.SetActive(isPlaneVisible);
        }

        // DeleteButton.OnClicked 이벤트가 발생하면 자동 호출
        public void ClearObjects()
        {
            for (int i = 0; i < spawned.Count; i++) Destroy(spawned[i]);
            spawned.Clear();
            UpdateUI();
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }

        private void UpdateUI()
        {
            statusText.text = "Floor: " + floorCount + " | Wall: " + wallCount + " | Placed: " + spawned.Count;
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
