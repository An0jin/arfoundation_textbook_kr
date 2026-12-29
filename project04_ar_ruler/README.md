# 프로젝트 4: AR 거리 측정 앱 (AR Ruler — Raycast + LineRenderer)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 현실 평면 위 두 지점을 터치해 **`LineRenderer` 직선으로 연결하고 실제 거리(`cm` / `m`)를 계산**하는 AR 줄자 앱을 단일 스크립트(`ARRulerApp.cs`)로 완성한다.

---

## 1. 학습 목표

- Unity AR Foundation에서 **1 Unity Unit = 현실 1미터(m)** 좌표 축척을 이해한다.
- `ARRaycastManager.Raycast(..., TrackableType.PlaneWithinPolygon)`으로 시작점과 끝점의 3D 월드 좌표를 얻는다.
- `LineRenderer`의 `positionCount`와 `SetPosition(index, position)`으로 두 지점을 실시간 직선 연결한다.
- `Vector3.Distance(start, end)`로 실제 거리를 계산해 `cm` 및 `m` 단위로 화면에 출력한다.

---

## 2. 핵심 개념 정리

### 2.1 AR 실제 축척과 `Vector3.Distance()`

- ARCore / ARKit은 현실 공간을 미터(m) 단위로 추정해 Unity 월드 좌표에 1:1 매핑한다.
- 따라서 두 측정점의 `Vector3.Distance(pointA, pointB)` 결과는 그대로 **미터(`m`)** 단위이며, `× 100`을 하면 **센티미터(`cm`)**가 된다.

### 2.2 `LineRenderer` 핵심 설정

- **`Use World Space`**: 반드시 체크(`true`)해야 월드 좌표(`startPin.transform.position`, `endPin.transform.position`)가 그대로 그려진다.
- **`Width`**: 모바일 AR 줄자에서는 `0.008` ~ `0.01`(약 1cm 두께)이 가장 보기 좋다.
- **`positionCount = 0`**: 측정 초기화(`CLEAR`) 시 선을 숨기는 가장 간단한 방법이다.

---

## 3. 씬 구성 (`Assets/Scenes/ARRulerScene.unity`)

1. `AR Session` (`XR > AR Session`)
2. `XR Origin (Mobile AR)` (`ARPlaneManager` + `AR Default Plane.prefab` + `Detection Mode: Horizontal, Vertical`, `ARRaycastManager`, `Main Camera`에 `AROcclusionManager`)
3. `MeasureLine` (`LineRenderer`, `Use World Space = true`, `Width = 0.01`, URP Unlit 노란색 머티리얼)
4. `RulerUICanvas` (`1080 x 1920`, Scale With Screen Size)
   - 상단 `StatusPanel / DistanceText`: 측정 안내 및 `Distance: 42.5 cm (0.43 m)` 표시
   - 하단 중앙 `ClearButton`: 측정 핀과 선 초기화
5. `ARRulerApp` 오브젝트에 단일 스크립트 **`ARRulerApp.cs`** 부착 및 참조 연결 (`Assets/Prefabs/MeasurePin.prefab` 연결)

![씬 Hierarchy 구성](images/01_ruler_scene_hierarchy.png)

![실행 화면 — 두 지점 연결 및 거리(cm/m) 측정 결과](images/02_ruler_runtime_measured.png)

---

## 4. 핵심 스크립트 (`Assets/Scripts/ARRulerApp.cs`)

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project04
{
    public class ARRulerApp : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject pinPrefab;
        [SerializeField] private LineRenderer measureLine;
        [SerializeField] private Button clearButton;
        [SerializeField] private Text distanceText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private GameObject startPin;
        private GameObject endPin;

        private void Start()
        {
            clearButton.onClick.AddListener(OnClickClear);
            measureLine.positionCount = 0; // 시작 시 선 숨김
            distanceText.text = "Tap Start Point";
        }

        private void OnDestroy()
        {
            clearButton.onClick.RemoveListener(OnClickClear);
        }

        private void Update()
        {
            HandleMeasureTap();
        }

        private void HandleMeasureTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;

            // 인식된 평면 다각형 내부를 터치했을 때만 측정점 배치
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            Vector3 point = hits[0].pose.position;

            if (startPin == null)
            {
                SetStartPoint(point);
            }
            else if (endPin == null)
            {
                SetEndPointAndMeasure(point);
            }
        }

        private void SetStartPoint(Vector3 point)
        {
            startPin = Instantiate(pinPrefab, point, Quaternion.identity);
            distanceText.text = "Tap End Point";
        }

        private void SetEndPointAndMeasure(Vector3 point)
        {
            endPin = Instantiate(pinPrefab, point, Quaternion.identity);

            // 두 지점을 LineRenderer 직선으로 연결
            measureLine.positionCount = 2;
            measureLine.SetPosition(0, startPin.transform.position);
            measureLine.SetPosition(1, endPin.transform.position);

            // Unity AR 좌표 1.0 = 현실 1미터(m)
            float meters = Vector3.Distance(startPin.transform.position, endPin.transform.position);
            float cm = meters * 100f;
            distanceText.text = "Distance: " + cm.ToString("F1") + " cm (" + meters.ToString("F2") + " m)";
        }

        public void OnClickClear()
        {
            if (startPin != null) Destroy(startPin);
            if (endPin != null) Destroy(endPin);
            startPin = null;
            endPin = null;
            measureLine.positionCount = 0;
            distanceText.text = "Tap Start Point";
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

## 5. 테스트 방법 (XR Simulation)

1. `Assets/Scenes/ARRulerScene.unity`를 열고 **Play(▶)** 실행
2. Game View를 클릭해 포커스를 준 뒤, 우클릭 드래그 + `W/A/S/D`로 바닥을 스캔해 `AR Default Plane` 생성
3. 평면 위 첫 번째 지점을 **좌클릭** → 빨간 핀 생성 (`Tap End Point`)
4. 평면 위 두 번째 지점을 **좌클릭** → 두 번째 핀 + 노란 직선 연결 + 상단 `Distance: XX.X cm (0.XX m)` 출력
5. 하단 **`CLEAR`** 버튼으로 초기화 후 재측정 확인
