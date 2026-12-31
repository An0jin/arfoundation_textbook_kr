# 2강. 평면 인식 & 오브젝트 배치 (역할 분리 · C# 이벤트 · 코드 0줄 오클루전)

> **수업 흐름**
>
> 1. **바닥과 벽에 돗자리 깔기** (`ARPlaneManager` + `AR Default Plane` — 코드 0줄 체험)
> 2. **화면 터치로 평면 위 큐브 배치하기** (`ARRaycastManager` + `ObjectPlacer.cs`)
> 3. **바닥·벽 개수 세고 평면 숨기기** (`trackablesChanged`, `PlaneAlignment`, `PlaneController.cs`)
> 4. **C# 이벤트로 UI 분리하기** (`event Action` vs `event Func` + `StatusUI.cs`)
> 5. **현실 손·가구 뒤에 숨기기** (`AROcclusionManager` — 코드 0줄)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 현실 바닥과 벽을 인식하고, 화면을 터치해 3D 오브젝트를 배치하는 실전 AR 앱을 단계별로 조립해 봅니다.

---

## 1단계. 바닥과 벽에 돗자리 깔기 (`ARPlaneManager` — 코드 0줄)

### 1-1. `ARPlaneManager` 개념

스마트폰 카메라로 방을 비추면 **평평한 바닥이나 벽을 찾아서, 그 위에 반투명 돗자리(`AR Default Plane`)를 자동으로 깔아주는 컴포넌트**입니다.
`XR Origin` 오브젝트에 붙여서 사용하며, 핵심 설정은 딱 2개입니다.

- **`Plane Prefab`** : 바닥이나 벽을 찾았을 때 그 위에 깔아줄 프리팹 (`AR Default Plane.prefab` 연결)
- **`Detection Mode`** : 바닥만 찾을지, 벽까지 같이 찾을지 선택

| `Detection Mode` 값 | 언제 쓰나요?                                    |
| :-------------------- | :---------------------------------------------- |
| `Horizontal`        | 바닥·책상 위에만 물건을 놓을 때                |
| `Vertical`          | 벽에 액자·포스터를 걸 때                       |
| `Everything`        | 바닥과 벽을 모두 인식할 때 *(이번 실습 선택)* |
| `Nothing`           | 평면 인식을 잠시 꺼둘 때                        |

### 1-2. Unity 에디터에서 바로 붙여 보기 (`Assets/Scenes/PlaneDetectionScene.unity`)

1. Hierarchy 우클릭 → **`XR > AR Session`**, **`XR > XR Origin (Mobile AR)`** 생성
2. Hierarchy 우클릭 → **`XR > AR Default Plane`** 생성 → Project 창 `Assets/Prefabs/` 폴더로 드래그해 프리팹화
3. **⚠️ 중요**: 프리팹으로 만든 뒤 **Hierarchy에 남아 있는 원본 `AR Default Plane`은 반드시 삭제**합니다. *(남겨두면 평면 인식 전에도 원점에 엉뚱한 판이 떠 있습니다.)*
4. `XR Origin` 선택 → `Add Component` → **`AR Plane Manager`** 추가 → `Plane Prefab`에 `AR Default Plane.prefab` 연결, `Detection Mode = Everything`

![씬 Hierarchy 구성](images/01_plane_scene_hierarchy.png)

![XR Origin Inspector — ARPlaneManager에 AR Default Plane 연결](images/03_xr_origin_inspector_annotated.jpg)

### ⚠️ 잠깐! 에디터 Play(▶)를 눌렀는데 평면이 안 보이나요?

`XR Simulation`은 카메라가 **조금이라도 움직여야(`0.025m` 이상 이동 또는 `4도` 이상 회전)** 주변 스캔을 시작합니다.
Game View 안을 클릭한 뒤 **마우스 우클릭을 누른 채 바닥을 바라보며 `W/A/S/D`로 살짝 움직여 보세요.** 노란색 반투명 평면이 바로 나타납니다!

![XR Simulation 평면 인식 실행 화면](images/04_plane_detected_runtime.png)

---

## 2단계. 화면 터치로 평면 위 큐브 배치하기 (`ARRaycastManager` + `ObjectPlacer.cs`)

### 2-1. `Raycast`와 `Pointer` 개념 (2D 터치 → 3D 바닥 좌표 찾기)

스마트폰 화면은 평면(2D)이지만, 큐브를 놓을 현실 바닥은 입체 공간(3D)입니다.
**Raycast(레이캐스트)** 는 **내가 손가락으로 누른 2D 화면 위치에서 보이지 않는 레이저를 앞으로 쭉 쏘아, 현실 바닥(3D 평면)과 부딪힌 정확한 위치(`Pose`)를 찾아 주는 기능**입니다.

| 코드 표현                                       | 쉬운 뜻                                                   | 왜 쓰나요?                                                                |
| :---------------------------------------------- | :-------------------------------------------------------- | :------------------------------------------------------------------------ |
| **`Pointer.current`**                   | 현재 입력 장치 *(마우스 또는 터치)*                     | PC 에디터 클릭과 스마트폰 터치를 한 코드로 처리                           |
| **`pointer.press.wasPressedThisFrame`** | **방금 이 프레임에 눌렀는가?** (`true`/`false`) | 누르고 있는 동안 큐브가 매 프레임 수십 개 생기는 것 방지                  |
| **`pointer.position.ReadValue()`**      | 방금 누른 화면의 **2D 픽셀 좌표 `(X, Y)`** 읽기   | 레이저를 쏠 출발 지점 계산 *(New Input System 표준)*                    |
| **`TrackableType.PlaneWithinPolygon`**  | 인식된 평면 **경계 안쪽**만 맞추기                  | 바닥이 없는 허공에 큐브가 둥둥 뜨는 현상 방지                             |
| **`hits[0].pose` (`Pose`)**           | 레이저가 맞은 지점의 **위치 + 회전** 묶음           | `pose.position`(3D 위치)과 `pose.rotation`(기울기)에 그대로 큐브 생성 |

- **하단 버튼 영역 제외 (`tapPos.y < Screen.height * 0.2f`)** : 하단 UI 버튼을 눌렀을 때 버튼 뒤 바닥에 큐브가 같이 생기는 실수를 1줄로 막아줍니다.

### 2-2. 배치용 프리팹 & `ObjectPlacer.cs` 작성하기

1. `Assets/Prefabs/PlacedObject.prefab` 준비 (바닥에 절반이 파묻히지 않도록 큐브 크기를 `0.15`로 두고 자식 메쉬를 `Y = 0.075` 위로 올려둡니다.)
2. `XR Origin`에 **`AR Raycast Manager`** 컴포넌트 추가
3. 빈 오브젝트 `ARPlacementApp`에 아래 **`Assets/Scripts/ObjectPlacer.cs`** 부착 (`raycastManager`, `objectPrefab` 연결)
4. 하단 `ClearObjectsButton`의 Inspector **`On Click ()`** 에 `ObjectPlacer.ClearObjects()` 연결

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class ObjectPlacer : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;

        public event Action<int> OnPlacedCountChanged;

        private List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private List<GameObject> spawned = new List<GameObject>();

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Vector2 tapPos = pointer.position.ReadValue();
            if (tapPos.y < Screen.height * 0.2f) return; // ponytail: assumes UI is in bottom 20%; use EventSystem if UI moves

            if (!raycastManager.Raycast(tapPos, hits, TrackableType.PlaneWithinPolygon)) return;

            Pose pose = hits[0].pose;
            spawned.Add(Instantiate(objectPrefab, pose.position, pose.rotation));
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }

        public void ClearObjects()
        {
            for (int i = 0; i < spawned.Count; i++) Destroy(spawned[i]);
            spawned.Clear();
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }
    }
}
```

이제 Play(▶) 상태에서 노란색 평면 위를 **좌클릭(또는 터치)** 하면 큐브가 바닥 위에 딱 맞게 올라가고, `CLEAR` 버튼으로 한 번에 지울 수 있습니다!

![AR Raycast로 평면 위 오브젝트 배치 완료 화면](images/05_object_placed_runtime.png)

---

## 3단계. 바닥·벽 개수 세고 평면 숨기기 (`trackablesChanged` + `PlaneController.cs`)

### 3-1. `trackablesChanged` 와 `ARTrackablesChangedEventArgs<ARPlane>`

AR Foundation 6에서는 새 평면이 생기거나 크기가 바뀔 때마다 **`planeManager.trackablesChanged`** 이벤트가 자동 호출됩니다. *(구버전 `planesChanged`는 폐기되어 쓰지 않습니다.)*

이때 이벤트가 넘겨주는 **`ARTrackablesChangedEventArgs<ARPlane> args`** 는 **"방금 바뀐 평면들을 3칸으로 정리해 담은 택배 상자"** 라고 생각하면 쉽습니다.

| `args` 내부 목록         | 뜻                                             | 이번 실습 활용                                                          |
| :------------------------- | :--------------------------------------------- | :---------------------------------------------------------------------- |
| **`args.added`**   | 이번 프레임에 **새로 인식된** 평면들     | 평면을 숨겨둔 상태(`isPlaneVisible == false`)라면 새 평면도 같이 숨김 |
| **`args.updated`** | 크기가 커지거나 모양이 **갱신된** 평면들 | *(필요 시 사용)*                                                      |
| **`args.removed`** | 합쳐지거나 **사라진** 평면들             | *(필요 시 사용)*                                                      |

*(참고: 5강 `ARFaceManager`에서는 `ARTrackablesChangedEventArgs<ARFace>`, 7강 `ARTrackedImageManager`에서는 `ARTrackablesChangedEventArgs<ARTrackedImage>`처럼 `< >` 안의 타입만 바뀝니다.)*

- **`planeManager.trackables`** : 현재 AR이 추적 중인 **모든 평면 목록**입니다. `foreach`로 돌며 바닥과 벽 개수를 셉니다.

그리고 각 평면은 **`plane.alignment`** 값으로 바닥인지 벽인지 스스로 알려줍니다.

| `PlaneAlignment` 값 | 의미               | 예시                         |
| :-------------------- | :----------------- | :--------------------------- |
| `HorizontalUp`      | 위를 향한 수평면   | **바닥, 책상, 테이블** |
| `HorizontalDown`    | 아래를 향한 수평면 | **천장**               |
| `Vertical`          | 수직면             | **벽면, 문, 칠판**     |

### 3-2. `Assets/Scripts/PlaneController.cs` 작성하기

평면 관리와 숨기기 토글을 담당하는 **`PlaneController.cs`** 를 `ARPlacementApp`에 붙이고 `planeManager`를 연결합니다.
하단 `TogglePlanesButton`의 Inspector **`On Click ()`** 에는 `PlaneController.TogglePlanes()`를 연결합니다.

```csharp
using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class PlaneController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        // 바닥(floor), 벽(wall) 개수가 바뀔 때 구독자에게 알림
        public event Action<int, int> OnPlaneCountChanged;

        private bool isPlaneVisible = true;

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            foreach (ARPlane plane in args.added)
                plane.gameObject.SetActive(isPlaneVisible);

            int floorCount = 0;
            int wallCount = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp) floorCount++;
                else if (plane.alignment == PlaneAlignment.Vertical) wallCount++;
            }

            OnPlaneCountChanged?.Invoke(floorCount, wallCount);
        }

        // TogglePlanesButton의 Inspector OnClick()에 연결
        public void TogglePlanes()
        {
            isPlaneVisible = !isPlaneVisible;
            foreach (ARPlane plane in planeManager.trackables)
                plane.gameObject.SetActive(isPlaneVisible);
        }
    }
}
```

---

## 4단계. C# 이벤트로 UI 분리하기 (`event Action` vs `event Func` + `StatusUI.cs`)

### ☕ 잠깐! 왜 `ObjectPlacer`와 `PlaneController`에 `Text` UI를 직접 넣지 않았을까요?

한 클래스에 평면 계산 + 물건 배치 + UI 텍스트까지 다 넣으면 코드가 금방 길어지고 수정하기 어려워집니다.
대신 **유튜브 채널 구독과 알림종**처럼 연결하면 클래스가 깔끔하게 나뉩니다!

- **`PlaneController` / `ObjectPlacer` (발행자)** : 숫자가 바뀔 때 `OnPlaneCountChanged?.Invoke(...)`로 **알림만 발송**합니다. UI가 화면에 있는지 없는지 전혀 몰라도 됩니다.
- **`StatusUI` (구독자)** : **`OnEnable()`** 에서 `+=` 로 구독해 두었다가 알림이 오면 텍스트만 바꾸고, **`OnDisable()`** 에서 반드시 `-=` 로 구독을 해제합니다.

### `event Action` vs `event Func` 한눈에 비교

| 구분                | `event Action<T>`                               | `event Func<T, TResult>`                                                |
| :------------------ | :------------------------------------------------ | :------------------------------------------------------------------------ |
| **반환값**    | 없음 (`void`)                                   | **있음** *(맨 마지막 타입이 반환 타입, 예: `Func<int, bool>`)*  |
| **일상 비유** | *"바닥 개수 바뀌었어요!"* *(일방 알림)*       | *"지금 배치해도 될까요?"* → `true`/`false` *(질문 후 답변 받기)* |
| **실무 용도** | UI 갱신, 효과음 재생 등 **대부분의 이벤트** | 외부 조건 검사·값 계산 콜백                                              |

> **⚠️ 왜 `event`에는 거의 항상 `Action`을 쓸까요?**
> 구독자가 2명 이상 붙어 있을 때 `Func`를 호출하면 **맨 마지막 구독자의 반환값만 남고 앞선 구독자의 반환값은 버려집니다.** 따라서 여러 곳이 구독할 수 있는 이벤트에는 `event Action`을 쓰는 것이 정석입니다.

### 전체 연결 구조 & `Assets/Scripts/StatusUI.cs`

```mermaid
flowchart LR
    Tog["TogglePlanesButton (OnClick)"] -->|"TogglePlanes()"| PC["PlaneController.cs"]
    Clr["ClearObjectsButton (OnClick)"] -->|"ClearObjects()"| OP["ObjectPlacer.cs"]
    Tap["화면 터치 (Pointer)"] --> OP
    PC -->|"event Action<int, int>"| UI["StatusUI.cs"]
    OP -->|"event Action<int>"| UI
```

![Game View UI 레이아웃](images/02_plane_game_view.png)

상단 `StatusPanel`에 **`StatusUI.cs`** 를 붙이고 `planeController`, `objectPlacer`, `statusText`를 드래그해 연결합니다.

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    public class StatusUI : MonoBehaviour
    {
        [SerializeField] private PlaneController planeController;
        [SerializeField] private ObjectPlacer objectPlacer;
        [SerializeField] private Text statusText;

        private int floorCount;
        private int wallCount;
        private int placedCount;

        private void OnEnable()
        {
            planeController.OnPlaneCountChanged += HandlePlaneCountChanged;
            objectPlacer.OnPlacedCountChanged += HandlePlacedCountChanged;
            RefreshText();
        }

        private void OnDisable()
        {
            planeController.OnPlaneCountChanged -= HandlePlaneCountChanged;
            objectPlacer.OnPlacedCountChanged -= HandlePlacedCountChanged;
        }

        private void HandlePlaneCountChanged(int floor, int wall)
        {
            floorCount = floor;
            wallCount = wall;
            RefreshText();
        }

        private void HandlePlacedCountChanged(int placed)
        {
            placedCount = placed;
            RefreshText();
        }

        private void RefreshText()
        {
            statusText.text = "Floor: " + floorCount + " | Wall: " + wallCount + " | Placed: " + placedCount;
        }
    }
}
```

---

## 5단계. 현실 손·가구 뒤에 숨기기 (`AROcclusionManager` — 코드 0줄)

가상 큐브를 바닥에 놓았는데 내 손을 큐브 앞으로 가져가도 큐브가 손 위에 떠 보이면 어색합니다.
**오클루전(Occlusion)** 은 현실 물체의 깊이(거리)를 계산해 **가상 물체가 현실 물체 뒤로 자연스럽게 가려지게 만드는 기능**이며, **코드 0줄**로 켤 수 있습니다.

1. `XR Origin > Camera Offset > Main Camera` 선택
2. `Add Component` → **`AR Occlusion Manager`** 추가
3. 아래 2개 옵션만 설정합니다.
   - ① **`Environment Depth Mode`** : `Medium` *(성능과 깊이 품질의 균형)*
   - ② **`Occlusion Preference Mode`** : `Prefer Environment Occlusion`

![Main Camera Inspector — AR Occlusion Manager 설정](images/06_occlusion_manager_inspector_annotated.png)

*(참고: Depth API를 지원하지 않는 일부 구형 Android 기기에서는 오클루전이 자동 생략됩니다.)*

---

## ✏️ 미니 실습

바닥에 큐브를 **최대 5개까지만** 배치할 수 있도록 `ObjectPlacer.cs`에 제한 조건을 추가해 보세요. (5개가 넘으면 터치해도 더 이상 생성되지 않도록!)

<details>
<summary>정답 보기</summary>

`ObjectPlacer.cs`의 `Update()` 안에서 `Instantiate` 직전에 아래 한 줄을 추가하면 됩니다.

```csharp
if (spawned.Count >= 5) return;
```

</details>

---

**다음 시간 예고**: 3강에서는 바닥(`HorizontalUp`) 조건문으로 **로봇 캐릭터 1마리만 배치**하고, 방향키 버튼으로 걸어 다니다가 **현실 벽면에 부딪히면 멈추는** 인터랙션 AR 앱을 만들어 봅니다!
