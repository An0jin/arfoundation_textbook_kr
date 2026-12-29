# 3강. 평면 위 캐릭터 이동 & 현실 벽 충돌 정지

> **수업 흐름**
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

| 오브젝트 | 부착할 스크립트 / 컴포넌트 | Inspector 연결 |
| :--- | :--- | :--- |
| `XR Origin` | `ARPlaneManager`, `ARRaycastManager` | `Plane Prefab` = `AR Default Plane.prefab`, `Detection Mode = Everything` |
| `ARCharacterApp` | `ARCharacterApp.cs` | `raycastManager`, `playerPrefab` (`ARRobot.prefab`), `statusText` |
| `Up/Down/Left/RightButton` | `MoveButton.cs` *(각 버튼에 부착)* | `direction` = `(0,1)` / `(0,-1)` / `(-1,0)` / `(1,0)`, `characterApp` |
| `DeleteButton` | `DeleteButton.cs` | `characterApp` |
| `ARRobot.prefab` | `Player.cs`, `Animator`, `Rigidbody`, `BoxCollider` | Layer = `Ignore Raycast` *(자신의 콜라이더가 벽으로 오인되지 않도록)* |

![씬 Hierarchy 구성](images/01_character_scene_hierarchy.png)

![Game View — D-Pad 방향키 및 삭제 UI](images/02_character_game_view.png)

---

## 2단계. 바닥에만 캐릭터 1마리 소환하기 (`ARCharacterApp.cs`)

2강에서는 바닥이든 벽이든 터치한 곳에 무조건 큐브를 놓았습니다.
이번에는 **사람 캐릭터**이므로 벽에 옆으로 붙으면 어색합니다! 그래서 아래 두 가지 조건을 추가합니다.
1. `if (currentPlayer == null)` : 이미 캐릭터가 나와 있으면 또 생성하지 않고 **딱 1마리만 유지**합니다.
2. `if (plane.alignment != PlaneAlignment.HorizontalUp)` : **위쪽 수평면(바닥)** 일 때만 생성하고, 벽을 누르면 안내 문구를 띄웁니다.

### `Assets/Scripts/ARCharacterApp.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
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

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private Player currentPlayer;

        private void Start()
        {
            statusText.text = "Tap floor to spawn player";
        }

        private void Update()
        {
            if (currentPlayer == null) TrySpawnOnFloor();
        }

        private void TrySpawnOnFloor()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            ARPlane plane = hits[0].trackable as ARPlane;
            if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp)
            {
                statusText.text = "Wall detected - Tap FLOOR only";
                return;
            }

            currentPlayer = Instantiate(playerPrefab, hits[0].pose.position, Quaternion.identity);
            statusText.text = "Player Spawned";
        }

        // MoveButton에서 호출
        public void MovePlayer(Vector2 direction)
        {
            if (currentPlayer != null) currentPlayer.StartMove(direction.x, direction.y);
        }

        // DeleteButton에서 호출
        public void DeletePlayer()
        {
            if (currentPlayer == null) return;
            Destroy(currentPlayer.gameObject);
            currentPlayer = null;
            statusText.text = "Player Deleted - Tap floor";
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
```

---

## 3단계. 방향키·삭제 버튼 분리 조립하기 (`MoveButton.cs`, `DeleteButton.cs`)

`ARCharacterApp` 안에 버튼 5개를 다 연결하면 `OnClickUp`, `OnClickDown`, `OnClickLeft`, `OnClickRight` 같은 비슷한 코드가 끝없이 복붙됩니다.
대신 **버튼 하나에 작은 스크립트 1개**만 붙이면, Inspector에서 방향 값(`direction`)만 바꿔 4개 버튼에 그대로 재사용할 수 있습니다!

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

## 4단계. 카메라 기준 이동 · 걷기 애니메이션 · 벽 충돌 정지 (`Player.cs`)

캐릭터 프리팹(`ARRobot.prefab`)에 붙는 **`Player.cs`** 는 딱 3가지 일을 합니다.
1. **카메라 기준 방향 이동**: 내가 스마트폰을 들고 바라보는 앞쪽(`camTransform.forward`) 기준으로 앞/뒤/좌/우로 걷습니다. *(바닥을 수직으로 내려다볼 때 방향이 사라지지 않도록 `camTransform.up`으로 보정합니다.)*
2. **걷기 애니메이션 전환**: 움직이는 동안 `anim.SetBool("IsWalking", true)`, 멈추면 `false`로 바꿔 자연스럽게 팔다리를 흔듭니다.
3. **현실 벽 충돌 정지 (`Physics.SphereCast`)**: 캐릭터 앞쪽으로 작은 구슬(반지름 `0.05m`)을 살짝 굴려 보고, **`PlaneAlignment.Vertical` (벽면)** 에 닿으면 벽을 뚫고 지나가지 않고 즉시 멈춥니다!

### `Assets/Scripts/Player.cs` (`ARRobot.prefab`에 부착)

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class Player : MonoBehaviour
    {
        private Transform camTransform;
        private Animator anim;
        private bool isMoving;
        private Vector3 moveDir;
        private Quaternion targetRot;
        private float remainDist;

        private void Awake()
        {
            camTransform = Camera.main.transform;
            anim = GetComponent<Animator>();
            targetRot = transform.rotation;
        }

        private void Update()
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 720f * Time.deltaTime);
            if (!isMoving)
            {
                anim.SetBool("IsWalking", false);
                return;
            }

            if (IsWallAhead()) // 수직 AR 벽면 충돌 시 정지
            {
                isMoving = false;
                anim.SetBool("IsWalking", false);
                return;
            }

            MoveForward();
        }

        public void StartMove(float x, float y)
        {
            Vector3 forward = camTransform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) { forward = camTransform.up; forward.y = 0f; } // 바닥 수직 내려다봄 보정
            Vector3 right = camTransform.right;
            right.y = 0f;

            moveDir = (forward.normalized * y + right.normalized * x).normalized;
            targetRot = Quaternion.LookRotation(moveDir);
            remainDist = 0.25f;
            isMoving = true;
        }

        private void MoveForward()
        {
            float delta = 0.6f * Time.deltaTime;
            transform.position += moveDir * Mathf.Min(delta, remainDist);
            remainDist -= delta;
            if (remainDist <= 0f) isMoving = false;
            anim.SetBool("IsWalking", isMoving);
        }

        private bool IsWallAhead()
        {
            Vector3 origin = transform.position + Vector3.up * 0.12f;
            if (Physics.SphereCast(origin, 0.05f, moveDir, out RaycastHit hit, 0.18f))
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

`Player.cs`의 `StartMove()` 안에 있는 `remainDist` 값을 `0.25f`에서 `0.5f`로 바꾸면 됩니다.

```csharp
remainDist = 0.5f;
```

</details>

---

**다음 시간 예고**: 1대단원(평면 트래킹)을 모두 마쳤습니다! 4강부터는 **2대단원 페이스 트래킹**으로 넘어가, **코드 0줄**로 내 얼굴에 3D 마스크를 씌워 봅니다!
