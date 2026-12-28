# 프로젝트 3: 평면 인식 심화 — 바닥 조건 캐릭터 배치·삭제·UI 이동 및 벽 충돌 정지

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 **바닥(`HorizontalUp`) 조건문으로 `Player` 캐릭터 1마리만 배치·삭제**하고, **일반 `Button` 방향키(↑ ↓ ← →)로 캐릭터를 이동·애니메이션(`Animator.SetBool`)**시키며, **인식된 벽면(`AR Default Plane`의 `MeshCollider`)에 부딪히면 이동이 멈추는** 심화 AR 앱을 만든다.

---

## 1. 학습 목표
- `ARRaycastHit.trackable`과 `PlaneAlignment.HorizontalUp` 조건문으로 **바닥에만 캐릭터를 배치**하고 벽면 터치는 걸러낸다.
- 캐릭터 프리팹에 직접 **`Player.cs`**를 붙여 스스로 이동·회전·애니메이션·벽 충돌 정지를 처리한다.
- 복잡한 인터페이스 없이 일반 **`Button.onClick.AddListener()`**만으로 4방향 이동과 삭제 버튼을 구현한다.
- 캐릭터 허리 높이에서 진행 방향으로 수평 `Physics.Raycast`를 발사해 **`AR Default Plane`의 수직 `MeshCollider` 벽면과 충돌 시 이동을 정지**시킨다.

---

## 2. 핵심 개념 정리

### 2.1 바닥만 허용하는 배치 조건문
```csharp
ARPlane hitPlane = raycastHits[0].trackable as ARPlane;
if (hitPlane.alignment != PlaneAlignment.HorizontalUp)
{
    LastMessage = "Wall detected - Tap FLOOR only";
    return;
}
```
- `ARPlaneManager`의 `Detection Mode`가 `Horizontal, Vertical`로 켜져 있어 바닥과 벽면이 모두 인식된다.
- 캐릭터는 바닥에만 생성되어야 하므로 `hitPlane.alignment == PlaneAlignment.HorizontalUp` 조건을 통과할 때만 `Instantiate`한다.

### 2.2 벽 충돌 정지 원리 (`AR Default Plane` + 수평 `Physics.Raycast`)
- `AR Default Plane` 프리팹에는 기본적으로 **`MeshCollider`**가 포함되어 있어, 인식된 벽면(`Vertical`) 자체가 물리 충돌체가 된다.
- 캐릭터에 `Rigidbody`나 `CharacterController`를 붙이면 AR 평면이 실시간 갱신될 때 캐릭터가 떨리거나 바닥 아래로 추락하는 버그가 잦다.
- 대신 **이동 직전 캐릭터 허리 높이(`y + 0.12m`)에서 이동 방향으로 짧은 수평 `Physics.Raycast(rayOrigin, moveDirection, 0.18f)`**를 쏘면:
  - 수평 바닥에는 절대 걸리지 않고, **앞을 막고 있는 수직 벽면(`ARPlane`)만 정확히 감지**해 이동을 멈춘다.

### 2.3 외부 `.fbx` 캐릭터 교체 방법
- 본 프로젝트는 외부 다운로드 없이 즉시 실행되도록 Unity 내장 프리미티브로 만든 **`ARRobot.prefab`**(`Player.cs` + `Animator` 포함)과 `Idle.anim` / `Walk.anim` / `ARRobotController` (`IsWalking` Bool 파라미터)를 사용한다.
- Meshy·Tripo3D·Mixamo에서 만든 AI 3D 캐릭터 `.fbx`로 교체하고 싶다면, 해당 모델 프리팹에 `Player.cs`를 붙이고 `AnimatorController`에 `IsWalking` Bool 파라미터만 동일하게 맞춘 뒤 `ARCharacterSpawner > Player Prefab` 슬롯만 교체하면 된다.

---

## 3. 씬 구성 (`Assets/Scenes/CharacterMoveScene.unity`)

1. `AR Session` (`XR > AR Session`)
2. `XR Origin (Mobile AR)` (`ARPlaneManager` + `AR Default Plane.prefab` + `Detection Mode: Horizontal, Vertical`, `ARRaycastManager`, `Main Camera`에 `AROcclusionManager`)
3. `CharacterUICanvas` (`1080 x 1920`, Scale With Screen Size)
   - 상단 `StatusPanel / StatusText`: 배치 안내 및 `Blocked by Wall!` 표시
   - 하단 좌측 방향키 D-Pad (`UpButton`, `DownButton`, `LeftButton`, `RightButton` — 일반 `Button`)
   - 하단 우측 `DeleteButton`: 배치된 캐릭터 삭제
4. `ARCharacterApp` 오브젝트에 `ARCharacterSpawner`와 `ARCharacterUIController` 부착 및 참조 연결

![씬 Hierarchy 구성](images/01_character_scene_hierarchy.png)

![Game View — D-Pad 방향키 및 삭제 UI](images/02_character_game_view.png)

![실행 화면 — 바닥에 배치된 ARRobot 캐릭터](images/03_character_runtime.png)

---

## 4. 핵심 스크립트 (단일 책임 원칙, SRP)

| 스크립트 | 부착 대상 | 책임 |
|---|---|---|
| `Assets/Scripts/Player.cs` | `ARRobot.prefab` | 스스로 이동·회전, 수평 `Physics.Raycast` 벽 충돌 정지, `Animator.SetBool` 제어 |
| `Assets/Scripts/ARCharacterSpawner.cs` | `ARCharacterApp` | 바닥(`HorizontalUp`) 조건문 배치(1마리 제한) 및 삭제 |
| `Assets/Scripts/ARCharacterUIController.cs` | `ARCharacterApp` | 일반 `Button.onClick.AddListener`로 4방향 이동·삭제 버튼 및 상태 텍스트 제어 |

### 4.1 `Player.cs`

```csharp
using UnityEngine;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 캐릭터 프리팹에 직접 부착해 스스로 이동·회전·애니메이션·벽 충돌 정지를 처리한다.
    /// </summary>
    public class Player : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float stepDistance = 0.25f;
        [SerializeField] private float wallCheckDistance = 0.18f;
        [SerializeField] private float rayOriginHeight = 0.12f;

        private Animator animator;
        private bool isMoving;
        private Vector3 moveDirection;
        private float remainingDistance;

        public bool IsBlockedByWall { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        /// <summary>
        /// 카메라 시점 기준으로 (x, y) 방향 한 걸음 이동을 시작한다.
        /// </summary>
        public void MoveStep(float x, float y)
        {
            Transform cam = Camera.main.transform;

            Vector3 forward = cam.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = cam.right;
            right.y = 0f;
            right.Normalize();

            moveDirection = (forward * y + right * x).normalized;
            transform.rotation = Quaternion.LookRotation(moveDirection);

            remainingDistance = stepDistance;
            isMoving = true;
            IsBlockedByWall = false;
        }

        private void Update()
        {
            if (!isMoving)
            {
                if (animator != null) animator.SetBool("IsWalking", false);
                return;
            }

            // 캐릭터 허리 높이에서 진행 방향으로 짧은 Raycast를 쏴 벽(수직 MeshCollider) 충돌을 검사한다.
            Vector3 rayOrigin = transform.position + Vector3.up * rayOriginHeight;
            if (Physics.Raycast(rayOrigin, moveDirection, wallCheckDistance))
            {
                isMoving = false;
                IsBlockedByWall = true;
                if (animator != null) animator.SetBool("IsWalking", false);
                return;
            }

            float delta = moveSpeed * Time.deltaTime;
            if (delta >= remainingDistance)
            {
                transform.position += moveDirection * remainingDistance;
                isMoving = false;
            }
            else
            {
                transform.position += moveDirection * delta;
                remainingDistance -= delta;
            }

            if (animator != null) animator.SetBool("IsWalking", isMoving);
        }
    }
}
```

### 4.2 `ARCharacterSpawner.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 바닥(HorizontalUp) 평면을 터치했을 때만 Player 1마리를 배치하고 삭제한다.
    /// </summary>
    public class ARCharacterSpawner : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private Player playerPrefab;

        private readonly List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();

        public Player CurrentPlayer { get; private set; }
        public string LastMessage { get; private set; } = "Tap floor to spawn player";

        private void Update()
        {
            if (CurrentPlayer != null) return;

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            TrySpawnOnFloor(pointer.position.ReadValue());
        }

        private void TrySpawnOnFloor(Vector2 screenPosition)
        {
            if (!raycastManager.Raycast(screenPosition, raycastHits, TrackableType.PlaneWithinPolygon))
            {
                return;
            }

            // 바닥(HorizontalUp) 평면일 때만 생성하고, 벽면이면 안내 메시지 표시
            ARPlane hitPlane = raycastHits[0].trackable as ARPlane;
            if (hitPlane == null) return;

            if (hitPlane.alignment != PlaneAlignment.HorizontalUp)
            {
                LastMessage = "Wall detected - Tap FLOOR only";
                return;
            }

            Pose hitPose = raycastHits[0].pose;
            CurrentPlayer = Instantiate(playerPrefab, hitPose.position, Quaternion.identity);
            LastMessage = "Player Spawned";
        }

        public void DeletePlayer()
        {
            if (CurrentPlayer != null)
            {
                Destroy(CurrentPlayer.gameObject);
                CurrentPlayer = null;
                LastMessage = "Player Deleted - Tap floor";
            }
        }
    }
}
```

### 4.3 `ARCharacterUIController.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 일반 Button.onClick.AddListener로 Player 이동 및 삭제 버튼, 상태 텍스트를 제어한다.
    /// </summary>
    public class ARCharacterUIController : MonoBehaviour
    {
        [SerializeField] private ARCharacterSpawner spawner;

        [Header("Direction Buttons")]
        [SerializeField] private Button upButton;
        [SerializeField] private Button downButton;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        [Header("Action UI")]
        [SerializeField] private Button deleteButton;
        [SerializeField] private Text statusText;

        private void Start()
        {
            upButton.onClick.AddListener(OnClickUp);
            downButton.onClick.AddListener(OnClickDown);
            leftButton.onClick.AddListener(OnClickLeft);
            rightButton.onClick.AddListener(OnClickRight);
            deleteButton.onClick.AddListener(OnClickDelete);
        }

        private void Update()
        {
            if (spawner.CurrentPlayer != null && spawner.CurrentPlayer.IsBlockedByWall)
            {
                statusText.text = "Blocked by Wall!";
            }
            else
            {
                statusText.text = spawner.LastMessage;
            }
        }

        public void OnClickUp()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(0f, 1f);
        }

        public void OnClickDown()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(0f, -1f);
        }

        public void OnClickLeft()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(-1f, 0f);
        }

        public void OnClickRight()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(1f, 0f);
        }

        public void OnClickDelete()
        {
            spawner.DeletePlayer();
        }
    }
}
```
