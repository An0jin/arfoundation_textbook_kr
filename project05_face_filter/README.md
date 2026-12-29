# 프로젝트 5: 페이스 트래킹 스크립트 제어 (`ColorButton`으로 얼굴 마스크 색상 변경)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 각 버튼 오브젝트에 **`ColorButton.cs`**를 부착해 버튼 색상 설정과 클릭 이벤트를 처리하고, **`ARFaceFilterApp.cs`**가 추적 중인 모든 `ARFace`의 마스크 색상을 실시간 변경하는 앱을 만든다.

---

## 1. 학습 목표

- 별도 머티리얼 에셋을 여러 개 만들지 않고 `MeshRenderer.material.color`만으로 얼굴 마스크 색상을 변경한다.
- 각 버튼 오브젝트에 **`ColorButton.cs`**를 붙여, **코드 수정 없이 Inspector에서 버튼 복제 + 색상 선택만으로 필터를 무한 확장**하는 Unity 컴포넌트 설계를 익힌다.
- `faceManager.trackablesChanged` 이벤트(`args.added`)로 얼굴이 재인식되어도 선택한 색상이 유지되도록 한다.

---

## 2. 클래스 구조 한눈에 보기

클래스가 2개(`ColorButton`, `ARFaceFilterApp`)로 나뉘므로, 오브젝트별 역할과 호출 흐름을 먼저 도식으로 확인한다.

```mermaid
flowchart LR
    Btn["RedButton / BlueButton / ... (ColorButton.cs)"] -->|"클릭 시 SetMaskColor(color, name)"| App["ARFaceFilterApp (ARFaceFilterApp.cs)"]
    App -->|"trackables 순회 / trackablesChanged 구독"| FM["XR Origin (ARFaceManager)"]
    FM -->|"MeshRenderer.material.color 변경"| Face["AR Default Face (인식된 얼굴 메시)"]
```

---

## 3. 씬 구성 (`Assets/Scenes/FaceFilterScene.unity`)

1. `AR Session` (`XR > AR Session`)
2. `XR Origin (Mobile AR)` (`ARFaceManager` + `AR Default Face.prefab`, `Main Camera` `ARCameraManager > Facing Direction = User`)
3. `FaceFilterUICanvas` (`1080 x 1920`, Scale With Screen Size)
   - 상단 `StatusPanel / StatusText`
   - 하단 색상 버튼 4개 (`RedButton`, `BlueButton`, `GreenButton`, `GoldButton`)

![FaceFilterScene UI](images/01_face_filter_game_view.png)

4. 각 색상 버튼(`RedButton` 등)에 **`ColorButton.cs`** 부착 후 Inspector 연결
   - ① **`Mask Color`**: 버튼 색상이자 얼굴 마스크에 적용할 색상 (`Alpha` 값으로 투명도 조절)
   - ② **`Color Name`**: 상단 상태 텍스트에 표시할 이름 (`Red`, `Blue`, `Green`, `Gold`)
   - ③ **`Face Filter App`**: 씬의 `ARFaceFilterApp` 오브젝트 연결

![ColorButton Inspector](images/02_color_button_inspector_annotated.png)

5. `ARFaceFilterApp` 오브젝트에 **`ARFaceFilterApp.cs`** 부착 후 Inspector 연결
   - ① **`Face Manager`**: `XR Origin`의 `ARFaceManager` 연결
   - ② **`Status Text`**: 상단 `StatusText` 연결

![ARFaceFilterApp Inspector](images/03_face_filter_app_inspector_annotated.png)

---

## 4. 핵심 스크립트 (오브젝트 기준 2파일 구성)

### 4.1 `Assets/Scripts/ColorButton.cs` (각 색상 버튼 오브젝트에 부착 — 38줄)

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project05
{
    /// <summary>
    /// 각 색상 버튼 오브젝트에 부착해 버튼 색상을 자동 적용하고, 클릭 시 AR 마스크 색상을 변경한다.
    /// </summary>
    public class ColorButton : MonoBehaviour
    {
        [SerializeField] private Color maskColor = Color.red;
        [SerializeField] private string colorName = "Red";
        [SerializeField] private ARFaceFilterApp faceFilterApp;

        private Button button;

        private void Start()
        {
            // 인스펙터에서 지정한 maskColor를 버튼 배경색에도 그대로 적용한다.
            Image buttonImage = GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = new Color(maskColor.r, maskColor.g, maskColor.b, 1f);
            }

            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickColor);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickColor);
        }

        public void OnClickColor()
        {
            faceFilterApp.SetMaskColor(maskColor, colorName);
        }
    }
}
```

### 4.2 `Assets/Scripts/ARFaceFilterApp.cs` (`ARFaceFilterApp` 매니저에 부착 — 55줄)

```csharp
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project05
{
    /// <summary>
    /// ARFaceManager의 얼굴 마스크 색상을 일괄 변경하고, 새로 인식된 얼굴에도 유지한다.
    /// </summary>
    public class ARFaceFilterApp : MonoBehaviour
    {
        [SerializeField] private ARFaceManager faceManager;
        [SerializeField] private Text statusText;

        private Color currentColor = new Color(0.95f, 0.2f, 0.25f, 0.65f);

        private void Start()
        {
            faceManager.trackablesChanged.AddListener(OnFacesChanged);
            statusText.text = "Mask: Red (Looking for face...)";
        }

        private void OnDestroy()
        {
            faceManager.trackablesChanged.RemoveListener(OnFacesChanged);
        }

        // 새로 인식된 얼굴에도 현재 선택된 색상을 자동 적용
        private void OnFacesChanged(ARTrackablesChangedEventArgs<ARFace> args)
        {
            for (int i = 0; i < args.added.Count; i++)
            {
                ApplyColorToFace(args.added[i], currentColor);
            }
        }

        public void SetMaskColor(Color newColor, string colorName)
        {
            currentColor = newColor;

            foreach (ARFace face in faceManager.trackables)
            {
                ApplyColorToFace(face, currentColor);
            }

            statusText.text = "Mask: " + colorName + " | Faces: " + faceManager.trackables.count;
        }

        private void ApplyColorToFace(ARFace face, Color color)
        {
            MeshRenderer mr = face.GetComponent<MeshRenderer>();
            if (mr != null) mr.material.color = color;
        }
    }
}
```

---

## 5. 테스트 방법 (Android 실기기)

1. `Assets/Scenes/FaceFilterScene.unity`를 Android 기기로 `Build And Run`
2. 전면 카메라에 얼굴을 비추면 기본 빨간색 반투명 마스크가 얼굴에 밀착된다.
3. 하단 **`RED` / `BLUE` / `GREEN` / `GOLD`** 버튼을 누르면 얼굴 마스크 색상이 즉시 변경된다.
