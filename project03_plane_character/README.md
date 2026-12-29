# 프로젝트 3: 평면 인식 심화 — 바닥 조건 캐릭터 배치·삭제·UI 이동 및 벽 충돌 정지

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 **바닥(`HorizontalUp`) 조건문으로 `Player` 캐릭터 1마리만 배치·삭제**하고, **일반 `Button` 방향키(↑ ↓ ← →)로 이동·애니메이션(`Animator.SetBool`)** 시키며, **인식된 벽면(`AR Default Plane`의 수직 `MeshCollider`)에 부딪히면 이동이 멈추는** 심화 AR 앱을 만든다.

---

## 1. 학습 목표
- `ARRaycastHit.trackable`과 `PlaneAlignment.HorizontalUp` 조건문으로 **바닥에만 캐릭터를 배치**하고 벽면 터치는 걸러낸다.
- 일반 **`Button.onClick.AddListener()`** 만으로 4방향 이동과 삭제 버튼을 구현한다.
- 매니저 오브젝트(`ARCharacterApp.cs`)와 캐릭터 프리팹(`Player.cs`)을 붙는 오브젝트 기준으로 깔끔하게 2개 파일(각 75~83줄)로 분리한다.
- 스마트폰을 바닥 수직으로 내려다볼 때도 방향이 깨지지 않도록 보정하고, `Physics.SphereCast`로 **수직 AR 벽면(`PlaneAlignment.Vertical`) 충돌 시 정지**시킨다.

---

## 2. 씬 구성 (`Assets/Scenes/CharacterMoveScene.unity`)

1. `AR Session` (`XR > AR Session`)
2. `XR Origin (Mobile AR)` (`ARPlaneManager` + `AR Default Plane.prefab` + `Detection Mode: Horizontal, Vertical`, `ARRaycastManager`, `Main Camera`에 `AROcclusionManager`)
3. `CharacterUICanvas` (`1080 x 1920`, Scale With Screen Size)
   - 상단 `StatusPanel / StatusText`
   - 하단 좌측 방향키 D-Pad (`UpButton`, `DownButton`, `LeftButton`, `RightButton`)
   - 하단 우측 `DeleteButton`
4. `ARCharacterApp` 오브젝트에 `ARCharacterApp.cs`, `ARRobot.prefab`에 `Player.cs` 부착 및 참조 연결

![씬 Hierarchy 구성](images/01_character_scene_hierarchy.png)

![Game View — D-Pad 방향키 및 삭제 UI](images/02_character_game_view.png)

![실행 화면 — 바닥에 배치된 ARRobot 캐릭터](images/03_character_runtime.png)

---

## 3. 클래스 구조 및 핵심 스크립트 (오브젝트 기준 컴포넌트 분리)

![ARCharacterApp 클래스 구조](https://mermaid.ink/svg/Zmxvd2NoYXJ0IExSCiAgICBUYXBbRmxvb3IgVGFwXSAtLT4gQXBwW0FSQ2hhcmFjdGVyQXBwXQogICAgTW92ZVs0eCBELVBhZCAtIE1vdmVCdXR0b24uY3NdIC0tPnxNb3ZlUGxheWVyIGRpcnwgQXBwCiAgICBEZWxbRGVsZXRlQnV0dG9uIC0gRGVsZXRlQnV0dG9uLmNzXSAtLT58RGVsZXRlUGxheWVyfCBBcHAKICAgIEFwcCAtLT58U3Bhd24gLyBNb3ZlIC8gRGVsZXRlfCBQW0FSUm9ib3QgLSBQbGF5ZXIuY3NdCiAgICBQIC0tPnxTcGhlcmVDYXN0fCBXYWxsW0FSUGxhbmUgVmVydGljYWxdCiAgICBQIC0tPnxJc1dhbGtpbmd8IEFuaW1bQW5pbWF0b3Jd)

### 3.1 `Assets/Scripts/Player.cs` (`ARRobot.prefab`에 부착)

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

### 3.2 `Assets/Scripts/MoveButton.cs` (방향키 버튼 4개에 각각 부착)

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

### 3.3 `Assets/Scripts/DeleteButton.cs` (`DeleteButton`에 부착)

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

### 3.4 `Assets/Scripts/ARCharacterApp.cs` (`ARCharacterApp` 매니저에 부착)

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
