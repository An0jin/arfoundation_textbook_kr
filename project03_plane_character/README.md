# 3강. 평면 위 캐릭터 이동 & 현실 벽 충돌 정지

> **수업 흐름**
>
> 1. **바닥에만 캐릭터 1마리 소환하기** (`HorizontalUp` 조건문 + `ARCharacterApp.cs`)
> 2. **방향키·삭제 버튼 분리 조립하기** (`MoveButton.cs`, `DeleteButton.cs`)
> 3. **카메라 기준 이동 · 걷기 애니메이션 · 현실 벽 충돌 정지** (`Player.cs`, `Animator.SetBool`, `SphereCast`)
> 4. **실행 확인 & 미니 실습** (XR Simulation 테스트 + 속도 조절 미션)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 **바닥(`HorizontalUp`)을 터치해 로봇 캐릭터 1마리를 배치**하고, **방향키 UI 버튼(↑ ↓ ← →)으로 걸어 다니다가 현실 벽에 부딪히면 멈추는** 인터랙션 AR 앱을 단계별로 만들어 봅니다.

---

## 1단계. 씬 구성과 전체 연결 흐름 보기

2강에서 배운 평면 인식 씬(`AR Session`, `XR Origin`, `ARPlaneManager`, `ARRaycastManager`, `AROcclusionManager`) 위에 방향키 UI와 캐릭터 프리팹을 추가합니다.

![ARCharacterApp 클래스 구조](https://mermaid.ink/svg/Zmxvd2NoYXJ0IExSCiAgICBUYXBbRmxvb3IgVGFwXSAtLT4gQXBwW0FSQ2hhcmFjdGVyQXBwXQogICAgTW92ZVs0eCBELVBhZCAtIE1vdmVCdXR0b24uY3NdIC0tPnxNb3ZlUGxheWVyIGRpcnwgQXBwCiAgICBEZWxbRGVsZXRlQnV0dG9uIC0gRGVsZXRlQnV0dG9uLmNzXSAtLT58RGVsZXRlUGxheWVyfCBBcHAKICAgIEFwcCAtLT58U3Bhd24gLyBNb3ZlIC8gRGVsZXRlfCBQW0FSUm9ib3QgLSBQbGF5ZXIuY3NdCiAgICBQIC0tPnxTcGhlcmVDYXN0fCBXYWxsW0FSUGxhbmUgVmVydGljYWxdCiAgICBQIC0tPnxJc1dhbGtpbmd8IEFuaW1bQW5pbWF0b3Jd)

### 씬 세팅 표 (`Assets/Scenes/CharacterMoveScene.unity`)

| 오브젝트                     | 부착할 스크립트 / 컴포넌트                                  | Inspector 연결                                                                    |
| :--------------------------- | :---------------------------------------------------------- | :-------------------------------------------------------------------------------- |
| `XR Origin`                | `ARPlaneManager`, `ARRaycastManager`                    | `Plane Prefab` = `AR Default Plane.prefab`, `Detection Mode = Everything`   |
| `ARCharacterApp`           | `ARCharacterApp.cs`                                       | `raycastManager`, `playerPrefab` (`ARRobot.prefab`), `statusText`         |
| `Up/Down/Left/RightButton` | `MoveButton.cs` *(각 버튼에 부착)*                      | `direction` = `(0,1)` / `(0,-1)` / `(-1,0)` / `(1,0)`, `characterApp` |
| `DeleteButton`             | `DeleteButton.cs`                                         | `characterApp`                                                                  |
| `ARRobot.prefab`           | `Player.cs`, `Animator`, `Rigidbody`, `BoxCollider` | Layer = `Ignore Raycast` *(자신의 콜라이더가 벽으로 오인되지 않도록)*         |

![씬 Hierarchy 구성](images/01_character_scene_hierarchy.png)

![Game View — D-Pad 방향키 및 삭제 UI](images/02_character_game_view.png)

---

## 2단계. 바닥에만 캐릭터 1마리 소환하기 (`ARCharacterApp.cs`)

2강에서는 바닥이든 벽이든 터치한 곳에 무조건 큐브를 놓았습니다.
이번에는 **사람 캐릭터**이므로 벽에 옆으로 붙으면 어색합니다! 그래서 아래 두 가지 조건을 추가합니다.

1. `if (currentPlayer != null) return;` : 이미 캐릭터가 나와 있으면 또 생성하지 않고 **딱 1마리만 유지**합니다.
2. `ARPlane plane = hits[0].trackable as ARPlane;` : 레이저에 맞은 대상이 평면(`ARPlane`)인지 안전하게 변환한 뒤, **`PlaneAlignment.HorizontalUp` (바닥)** 일 때만 생성합니다.
3. **`Quaternion.identity`** : *"회전값 0 (기울어지지 않고 똑바로 선 상태)"* 으로 캐릭터를 소환합니다.

### `Assets/Scripts/ARCharacterApp.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class ARCharacterApp : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private Player playerPrefab;
        [SerializeField] private Text statusText;

        private List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private Player currentPlayer;

        private void Start()
        {
            statusText.text = "Tap floor to spawn player";
        }

        private void Update()
        {
            if (currentPlayer != null) return;

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Vector2 tapPos = pointer.position.ReadValue();
            if (tapPos.y < Screen.height * 0.2f) return; // ponytail: assumes UI is in bottom 20%; use EventSystem if UI moves

            if (!raycastManager.Raycast(tapPos, hits, TrackableType.PlaneWithinPolygon)) return;

            ARPlane plane = hits[0].trackable as ARPlane;
            if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp)
            {
                statusText.text = "Wall detected - Tap FLOOR only";
                return;
            }

            currentPlayer = Instantiate(playerPrefab, hits[0].pose.position, Quaternion.identity);
            statusText.text = "Player Spawned";
        }

        public void MovePlayer(Vector2 direction)
        {
            if (currentPlayer != null) currentPlayer.Move(direction.x, direction.y);
        }

        public void DeletePlayer()
        {
            if (currentPlayer == null) return;
            Destroy(currentPlayer.gameObject);
            currentPlayer = null;
            statusText.text = "Player Deleted - Tap floor";
        }
    }
}
```

---

## 3단계. 방향키·삭제 버튼 분리 조립하기 (`MoveButton.cs`, `DeleteButton.cs`)

`ARCharacterApp` 안에 버튼 5개를 다 연결하면 `OnClickUp`, `OnClickDown`, `OnClickLeft`, `OnClickRight` 같은 비슷한 코드가 끝없이 복붙됩니다.
대신 **버튼 하나에 작은 스크립트 1개**만 붙이면, Inspector에서 방향 값(`direction`)만 바꿔 4개 버튼에 그대로 재사용할 수 있습니다!

- **`button.onClick.AddListener(...)` / `RemoveListener(...)`** : 1~2강에서는 Inspector의 `On Click ()`에서 직접 연결했지만, 이번처럼 버튼 자체에 스크립트를 붙일 때는 `Start()`에서 클릭 함수를 코드로 등록하고 `OnDestroy()`에서 해제합니다.

### 3-1. `Assets/Scripts/MoveButton.cs` (방향키 버튼 4개에 각각 부착)

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    public class MoveButton : MonoBehaviour
    {
        [SerializeField] private Vector2 direction;
        [SerializeField] private ARCharacterApp characterApp;

        private Button button;

        private void Start()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickMove);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickMove);
        }

        public void OnClickMove()
        {
            characterApp.MovePlayer(direction);
        }
    }
}
```

### 3-2. `Assets/Scripts/DeleteButton.cs` (`DeleteButton`에 부착)

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    public class DeleteButton : MonoBehaviour
    {
        [SerializeField] private ARCharacterApp characterApp;

        private Button button;

        private void Start()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickDelete);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickDelete);
        }

        public void OnClickDelete()
        {
            characterApp.DeletePlayer();
        }
    }
}
```

---

## 4단계. 방향 회전 · 이동 · 벽 충돌 정지 (`Player.cs`)

캐릭터 프리팹(`ARRobot.prefab`)에 붙는 **`Player.cs`** 는 딱 3가지 일을 합니다.

1. **방향 회전과 이동**: `new Vector3(x, 0f, y).normalized`로 이동 방향을 만들고, 그 방향을 바라본 뒤 `stepDistance`(`0.25m`)만큼 이동합니다.
2. **걷기 애니메이션 전환**: 움직이면 `anim.SetBool("IsWalking", true)`, 벽에 막히면 `false`로 전환합니다.
3. **현실 벽 충돌 정지 (`Physics.SphereCast`)**: 캐릭터 앞쪽으로 작은 공(반지름 `0.05m`)을 굴려 보고, **`PlaneAlignment.Vertical` (벽면)** 에 닿으면 멈춥니다!

| 코드 표현                             | 쉬운 뜻                                                                                 |
| :------------------------------------ | :-------------------------------------------------------------------------------------- |
| **`Quaternion.LookRotation(dir)`** | 캐릭터가 이동 방향(`dir`)을 바라보도록 회전                                           |
| **`Physics.SphereCast(...)`**      | 가는 레이저 대신 **두께가 있는 공(반지름 `0.05m`)** 을 앞으로 굴려 벽 충돌 감지 |

### `Assets/Scripts/Player.cs` (`ARRobot.prefab`에 부착)

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class Player : MonoBehaviour
    {
        public float stepDistance = 0.25f;

        private Animator anim;

        private void Awake()
        {
            anim = GetComponent<Animator>();
        }

        public void Move(float x, float y)
        {
            Vector3 dir = new Vector3(x, 0f, y).normalized; // ponytail: world XZ; project Camera.main.forward if camera-relative is needed
            transform.rotation = Quaternion.LookRotation(dir);

            if (IsWallAhead(dir))
            {
                anim.SetBool("IsWalking", false);
                return;
            }

            transform.position += dir * stepDistance;
            anim.SetBool("IsWalking", true);
        }

        private bool IsWallAhead(Vector3 dir)
        {
            Vector3 origin = transform.position + Vector3.up * 0.12f;
            if (Physics.SphereCast(origin, 0.05f, dir, out RaycastHit hit, stepDistance))
            {
                ARPlane plane = hit.collider.GetComponent<ARPlane>();
                if (plane != null && plane.alignment == PlaneAlignment.Vertical) return true;
            }
            return false;
        }
    }
}
```

### 실행 확인 (XR Simulation & Android 실기기)

1. `CharacterMoveScene.unity`를 열고 **Play(▶)** 실행 후 카메라를 살짝 움직여 바닥과 벽 평면을 인식합니다.
2. **벽**을 클릭하면 `"Wall detected - Tap FLOOR only"`가 뜨고, **바닥**을 클릭하면 로봇이 배치됩니다.
3. 좌측 하단 방향키(`UP / DOWN / LEFT / RIGHT`)로 로봇을 걷게 하고, 벽 쪽으로 이동시키면 벽 앞에서 멈추는 것을 확인합니다.
4. 우측 하단 `DELETE` 버튼으로 로봇을 지우고 다른 바닥 위치에 다시 소환해 봅니다.

![실행 화면 — 바닥에 배치된 ARRobot 캐릭터](images/03_character_runtime.png)

---

## ✏️ 미니 실습

방향키를 한 번 눌렀을 때 로봇이 **지금보다 2배 더 멀리(`0.5m`)** 걸어가도록 `Player.cs`에서 딱 한 줄만 수정해 보세요.

<details>
<summary>정답 보기</summary>

`ARRobot.prefab`의 Inspector에서 **`Step Distance`** 를 `0.25`에서 `0.5`로 바꾸면 코드 수정 없이 2배 멀리 이동합니다!

</details>

---

**다음 시간 예고**: 1대단원(평면 트래킹)을 모두 마쳤습니다! 4강부터는 **2대단원 페이스 트래킹**으로 넘어가, **코드 0줄**로 내 얼굴에 3D 마스크를 씌워 봅니다!
