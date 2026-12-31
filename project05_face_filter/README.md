# 5강. 페이스 트래킹 스크립트 제어 (`ColorButton`으로 마스크 색상 변경)

> **수업 흐름**
> 1. **왜 머티리얼 4개 대신 `Color` 값만 바꿀까요?** (`MeshRenderer.material.color` 원리)
> 2. **버튼 하나에 역할 하나: `ColorButton.cs`** (코드 수정 없이 버튼 복제만으로 필터 무한 확장!)
> 3. **얼굴이 다시 잡혀도 색상 유지하기: `ARFaceFilterApp.cs`** (`trackables` + `trackablesChanged`)
> 4. **Android 실기기 실행 확인 & 미니 실습**

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 각 버튼 오브젝트에 **`ColorButton.cs`** 를 부착해 버튼 색상 설정과 클릭을 처리하고, **`ARFaceFilterApp.cs`** 가 추적 중인 모든 얼굴 마스크의 색상을 실시간으로 변경하는 앱을 만들어 봅니다.

---

## 1단계. 전체 클래스 구조와 핵심 아이디어

빨강·파랑·초록·금색 필터를 만들 때 머티리얼 에셋을 4개 따로 만들고 스크립트에 슬롯을 4개씩 꽂으면, 색상이 10개로 늘어날 때마다 코드를 계속 고쳐야 합니다.
대신 아래처럼 역할을 나누면 **버튼을 복제(`Ctrl+D`)하고 색상만 고르면 코드 수정 0줄로 필터를 무한 확장**할 수 있습니다!

![ARFaceFilterApp 클래스 구조](https://mermaid.ink/svg/Zmxvd2NoYXJ0IExSCiAgICBCdG5bNHggQ29sb3IgQnV0dG9ucyAtIENvbG9yQnV0dG9uLmNzXSAtLT58U2V0TWFza0NvbG9yfCBBcHBbQVJGYWNlRmlsdGVyQXBwXQogICAgQXBwIC0tPnx0cmFja2FibGVzQ2hhbmdlZHwgRk1bQVJGYWNlTWFuYWdlcl0KICAgIEZNIC0tPnxtYXRlcmlhbC5jb2xvcnwgRmFjZVtBUiBEZWZhdWx0IEZhY2Vd)

| 오브젝트 | 부착할 스크립트 | 역할 |
| :--- | :--- | :--- |
| `RedButton` / `BlueButton` / `GreenButton` / `GoldButton` | `ColorButton.cs` | 자기 버튼 배경색을 칠하고, 눌리면 자신의 `maskColor`와 `colorName`을 전달 |
| `ARFaceFilterApp` | `ARFaceFilterApp.cs` | 현재 선택된 색상을 기억하고, 얼굴 메시의 `MeshRenderer.material.color`를 변경 |

![FaceFilterScene UI](images/01_face_filter_game_view.png)

---

## 2단계. 색상 버튼 컴포넌트 만들기 (`ColorButton.cs` — 38줄)

각 색상 버튼 오브젝트(`RedButton`, `BlueButton`, `GreenButton`, `GoldButton`)에 **`ColorButton.cs`** 를 붙이고 Inspector에서 아래 3개만 채웁니다.
- ① **`Mask Color`** : 버튼 색상이자 얼굴 마스크에 적용할 색상 (`Alpha` 값으로 투명도 조절)
- ② **`Color Name`** : 상단 상태 텍스트에 표시할 이름 (`Red`, `Blue`, `Green`, `Gold`)
- ③ **`Face Filter App`** : 씬의 `ARFaceFilterApp` 오브젝트 드래그 연결

> **💡 `new Color(r, g, b, 1f)` 에서 마지막 숫자는 무엇인가요?**
> Unity의 `Color`는 빨강(`r`), 초록(`g`), 파랑(`b`), **투명도(`a`, Alpha)** 4개 값(`0~1`)으로 이루어집니다. 마스크는 얼굴이 비쳐 보여야 하므로 `0.65f`(반투명)를 쓰고, 버튼 배경은 선명하게 보이도록 마지막 값만 **`1f` (완전 불투명)** 로 칠합니다.

![ColorButton Inspector](images/02_color_button_inspector_annotated.png)

### `Assets/Scripts/ColorButton.cs`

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

---

## 3단계. 얼굴 마스크 색상 제어하기 (`ARFaceFilterApp.cs` — 55줄)

### ⚠️ 잠깐! 얼굴이 카메라 밖으로 나갔다 다시 들어오면 왜 색이 초기화될까요?
얼굴이 새로 인식되면 `ARFaceManager`가 `AR Default Face.prefab`을 새로 생성하기 때문입니다.
그래서 `faceManager.trackablesChanged` 이벤트를 구독해 두고, **새 얼굴(`args.added`)이 생길 때마다 현재 선택된 `currentColor`를 자동으로 다시 칠해 주어야** 색이 풀리지 않습니다!

빈 오브젝트 `ARFaceFilterApp`에 **`ARFaceFilterApp.cs`** 를 붙이고 아래 2개를 연결합니다.
- ① **`Face Manager`** : `XR Origin`의 `ARFaceManager` 연결
- ② **`Status Text`** : 상단 `StatusText` 연결

### 코드에서 쓰는 핵심 API 2가지
- **`faceManager.trackables`** / **`.count`** : 현재 전면 카메라에 잡힌 모든 얼굴(`ARFace`) 목록과 개수입니다.
- **`mr.material.color`** : 얼굴 오브젝트의 겉면을 그리는 **`MeshRenderer`** 컴포넌트에서 재질(`material`)의 색상만 실시간으로 바꿉니다.

![ARFaceFilterApp Inspector](images/03_face_filter_app_inspector_annotated.png)

### `Assets/Scripts/ARFaceFilterApp.cs`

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

## 4단계. Android 실기기 실행 확인

1. `Assets/Scenes/FaceFilterScene.unity`를 1강 5단계와 같은 방법으로 **`.apk` 빌드**해 Android 스마트폰에 설치·실행합니다.
2. 전면 카메라에 얼굴을 비추면 기본 빨간색 반투명 마스크가 얼굴에 밀착됩니다.
3. 하단 **`RED` / `BLUE` / `GREEN` / `GOLD`** 버튼을 누를 때마다 마스크 색상과 상단 텍스트가 즉시 바뀝니다.
4. 카메라를 잠시 다른 곳으로 돌렸다가 다시 내 얼굴을 비춰도 **마지막에 고른 색상이 그대로 유지**되는지 확인합니다.

---

## ✏️ 미니 실습

**C# 코드를 단 한 줄도 수정하지 않고**, 하단에 **보라색(`Purple`) 필터 버튼**을 1개 더 추가해 보세요!

<details>
<summary>정답 보기</summary>

1. Hierarchy에서 `GoldButton`을 선택하고 `Ctrl + D`로 복제해 이름을 `PurpleButton`으로 바꿉니다.
2. `PurpleButton`의 `ColorButton` 컴포넌트에서 **`Mask Color`** 를 보라색(반투명 `Alpha 0.65`), **`Color Name`** 을 `Purple`로 바꾸고, 자식 텍스트를 `PURPLE`로 수정하면 끝입니다!

</details>

---

**다음 시간 예고**: 2대단원(페이스 트래킹)을 모두 마쳤습니다! 6강부터는 마지막 **3대단원 이미지 트래킹**으로 넘어가, **코드 0줄**로 인쇄된 카드나 책 표지 위에 3D 오브젝트를 띄워 봅니다!
