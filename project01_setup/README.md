# 1강. 환경 구축 & 전/후면 AR 카메라 앱

> **수업 흐름**
>
> 1. **AR Foundation 패키지 설치** (`AR Foundation` + `Google ARCore XR Plugin`)
> 2. **검은 화면 막기 & Android 빌드 세팅** (`XR Plug-in Management`, URP `ARBackgroundRendererFeature`, Android 필수 설정)
> 3. **AR 씬의 두 기둥 배치하기** (`AR Session` = 전원 스위치, `XR Origin` = 현실·가상 영점 조절기)
> 4. **버튼 1개로 전/후면 카메라 전환하기** (`ARCameraManager` + `CameraSwitcher.cs` 25줄)
> 5. **앱 아이콘 설정 & `.apk` 빌드해서 스마트폰에 설치하기** (`Default Icon`, `Build`, `.apk` 전송 설치)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 스마트폰 카메라 영상을 화면에 띄우고, **버튼 1개로 후면 카메라(`World`)와 전면 거울 모드(`User`)를 전환**하는 첫 번째 AR 앱을 만들어 봅니다.

---

## 1단계. AR Foundation 패키지 설치하기

Unity에서 AR 기능을 쓰려면 먼저 두 가지 공식 패키지를 설치해야 합니다.

- **`AR Foundation`** : Android(ARCore)와 iOS(ARKit)를 하나의 방식으로 다룰 수 있게 해주는 공통 뼈대입니다.
- **`Google ARCore XR Plugin`** : Android 스마트폰의 실제 카메라와 센서를 연결해 주는 드라이버입니다.

### 1-1. Package Manager 열기

상단 메뉴에서 **`Window > Package Management > Package Manager`** 를 클릭합니다.
*(Unity 6.1부터는 `Window > Package Manager`가 `Package Management` 하위 메뉴로 이동했습니다.)*

![Package Manager 진입 메뉴](images/00_open_package_manager_menu_annotated.jpg)

### 1-2. AR Foundation 설치

1. 좌측 사이드바에서 **`Sources > Unity Registry`** 를 선택합니다.
2. 검색창에 **`AR Foundation`** 을 입력하고 선택합니다.
3. 우측의 **`Install`** 버튼을 클릭합니다. (`XR Core Utilities`, `XR Plugin Management`가 함께 자동 설치됩니다.)

![AR Foundation 설치 화면](images/01_arfoundation_install_annotated.jpg)

### 1-3. Google ARCore XR Plugin 설치

같은 **`Unity Registry`** 탭에서 **`ARCore`** 를 검색해 **`Google ARCore XR Plugin`** 을 설치합니다.

![Google ARCore XR Plugin 설치 화면](images/02_arcore_install_annotated.png)

설치가 끝나면 좌측 **`Project > All Packages`** 탭에서 아래 4개 패키지가 모두 들어왔는지 확인합니다.

![설치 완료 패키지 목록](images/03_packages_installed.png)

---

## 2단계. 검은 화면 예방 & Android 빌드 세팅

### 2-1. XR Plug-in Management 켜기

패키지만 깔고 끝내면 실행해도 AR이 켜지지 않습니다.
**`Edit > Project Settings > XR Plug-in Management`** 에서 아래 두 곳을 체크합니다.

- **Android 탭**: `Google ARCore` 체크 *(스마트폰 실기기 실행용)*
- **PC(모니터 아이콘) 탭**: `XR Simulation` 체크 *(스마트폰 없이 PC 에디터에서 바로 테스트용)*

![XR Plug-in Management 설정](images/04_xr_plugin_management_annotated.jpg)

### ⚠️ 잠깐! URP에서 카메라가 검게 나오는 단골 실수 막기

URP 프로젝트에서는 카메라 배경을 그려주는 피처를 **직접 1개 추가**해야 합니다. 이걸 빼먹으면 스마트폰에서 앱을 켰을 때 카메라 영상 대신 **검은 화면**만 나옵니다!

1. Project 창에서 `Assets/Settings/Mobile_Renderer.asset` (및 에디터 테스트용 `PC_Renderer.asset`)을 선택합니다.
2. Inspector 하단의 **`Add Renderer Feature > AR Background Renderer Feature`** 를 추가합니다.

![URP ARBackgroundRendererFeature 설정](images/05_urp_ar_background_feature_annotated.png)

### 2-2. Android 빌드 필수 설정 4가지

**`File > Build Profiles`** 에서 **Android**로 플랫폼을 전환(`Switch Platform`)한 뒤, **`Player Settings > Android > Other Settings`** 에서 아래 4가지를 맞춥니다.

| 항목                           | 설정값                                      | 왜 필요한가요?                        |
| :----------------------------- | :------------------------------------------ | :------------------------------------ |
| **Graphics APIs**        | `OpenGLES3` *(Auto 해제)*               | ARCore 카메라 텍스처 호환성 확보      |
| **Minimum API Level**    | `API level 24` 이상 *(본 프로젝트: 26)* | ARCore 최소 지원 버전                 |
| **Scripting Backend**    | `IL2CPP`                                  | 64비트(ARM64) 빌드를 위한 필수 조건   |
| **Target Architectures** | `ARM64` 체크                              | 최신 Android 기기 및 스토어 필수 규격 |

---

## 3단계. AR 씬의 두 기둥 배치하기 (`AR Session` & `XR Origin`)

모든 AR 씬은 딱 **2개의 핵심 오브젝트**에서 시작합니다. 일상 비유로 기억하면 헷갈리지 않습니다.

```mermaid
flowchart LR
    Sess["AR Session (AR 전원 스위치)"] --> Orig["XR Origin (Mobile AR) (현실·가상 영점 조절기)"]
    Orig --> Cam["Main Camera (ARCameraManager + ARCameraBackground)"]
```

| 메뉴 / 오브젝트                          | 일상 비유                        | 핵심 역할                                                                                                                              |
| :--------------------------------------- | :------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------- |
| **`XR > AR Session`**            | **AR 전원 스위치**         | 스마트폰의 AR 트래킹을 켜고 끄고 초기화하는 총괄 관리자 *(씬에 1개만 배치)*                                                          |
| **`XR > XR Origin (Mobile AR)`** | **현실·가상 영점 조절기** | 현실 공간의 좌표를 Unity 월드 좌표로 맞춰 주는 기준점 *(구버전 `ARSessionOrigin` 대체)*                                            |
| ↳ **`Main Camera`**             | **AR 눈(카메라)**          | `TrackedPoseDriver`(스마트폰 움직임 추적) + `ARCameraManager`(카메라 제어) + `ARCameraBackground`(실제 영상 배경 출력) 자동 포함 |

### 씬 구성 (`Assets/Scenes/ARCameraScene.unity`)

1. 기본 씬에 있던 `Main Camera`는 삭제합니다. *(중복 카메라 방지)*
2. Hierarchy 우클릭 → **`XR > AR Session`** 생성
3. Hierarchy 우클릭 → **`XR > XR Origin (Mobile AR)`** 생성
4. Hierarchy 우클릭 → **`UI > Legacy > Button`** 생성 (`Canvas`와 `EventSystem`이 자동 생성됨)
   - `Canvas`의 **`Canvas Scaler`** : `UI Scale Mode = Scale With Screen Size`, `Reference Resolution = 1080 x 1920`
   - 생성된 버튼 이름을 **`SwitchCameraButton`** 으로 변경하고 화면 하단 중앙에 배치, 자식 `Text`를 `SWITCH CAMERA`로 입력
5. Hierarchy 우클릭 → **`Create Empty`** 생성 후 이름을 **`CameraSwitcher`** 로 변경

| Hierarchy 오브젝트                      | 핵심 역할                                                  |
| :-------------------------------------- | :--------------------------------------------------------- |
| `Directional Light`                   | 3D 물체를 비추는 기본 조명                                 |
| `AR Session`                          | AR 세션 시작·유지                                         |
| `XR Origin (Mobile AR)`               | AR 좌표 기준점 + 실제 카메라 영상 렌더링 (`Main Camera`) |
| `CameraUICanvas / SwitchCameraButton` | 전/후면 카메라 전환 UI 버튼                                |
| `CameraSwitcher`                      | `CameraSwitcher.cs` 스크립트 부착 대상                   |

![ARCameraScene Hierarchy](images/06_scene_hierarchy.png)

![Game View — SWITCH CAMERA 버튼](images/07_game_view_ui.png)

---

## 4단계. 버튼 1개로 전/후면 카메라 전환하기 (`CameraSwitcher.cs` — 25줄)

`ARCameraManager`의 **`requestedFacingDirection`** 값만 바꾸면 앱 실행 중에도 후면 카메라와 전면 거울 모드를 바로 오갈 수 있습니다.

| `CameraFacingDirection` 값 | 카메라 방향           | 결과                                                              |
| :--------------------------- | :-------------------- | :---------------------------------------------------------------- |
| `World` *(기본값)*       | **후면 카메라** | 스마트폰 뒤쪽 현실 세계가 화면에 그대로 나옴 *(일반 AR 카메라)* |
| `User`                     | **전면 카메라** | 내 얼굴이 화면에 비치는 **거울 모드**로 동작                |

### 코드에서 처음 나오는 핵심 문법 2가지
- **`[SerializeField]`** : `private` 변수를 Unity **Inspector 창에 슬롯으로 노출**해 드래그로 연결할 수 있게 해주는 표시입니다.
- **`arSession.Reset()`** : 카메라 방향이 바뀌었을 때 이전 공간 추적 데이터를 비우고 새 카메라로 AR을 깔끔하게 다시 시작합니다.

```mermaid
flowchart LR
    Btn["SwitchCameraButton (OnClick)"] -->|"SwitchCamera()"| Sw["CameraSwitcher.cs"]
    Sw -->|"World ↔ User 전환"| Cam["ARCameraManager"]
    Sw -->|"Reset()"| Sess["ARSession"]
```

| 오브젝트               | 컴포넌트 / 슬롯                                                  | 연결 대상                                        |
| :--------------------- | :--------------------------------------------------------------- | :----------------------------------------------- |
| `CameraSwitcher`     | `CameraSwitcher.cs` (① `arSession`, ② `arCameraManager`) | 씬의 `AR Session`, `Main Camera` 드래그 연결 |
| `SwitchCameraButton` | `Button > On Click ()`                                         | `CameraSwitcher.SwitchCamera()`                |

![CameraSwitcher Inspector](images/08_camera_switcher_inspector_annotated.png)

### `Assets/Scripts/CameraSwitcher.cs`

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    public class CameraSwitcher : MonoBehaviour
    {
        [SerializeField] private ARSession arSession;
        [SerializeField] private ARCameraManager arCameraManager;

        // SwitchCameraButton의 Inspector OnClick()에 연결
        public void SwitchCamera()
        {
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
            }
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
            }

            arSession.Reset(); // 카메라 방향 변경 후 AR 트래킹 재초기화
        }
    }
}
```

### 에디터 실행 확인 (`XR Simulation`)

- `ARCameraScene.unity`를 열고 **Play(▶)** 를 누르면 가상의 실내 방 화면이 보입니다. 마우스 우클릭 + `W/A/S/D`로 방 안을 돌아다닐 수 있습니다.

---

## 5단계. 앱 아이콘 설정 & `.apk` 빌드해서 스마트폰에 설치하기

에디터에서 동작을 확인했다면, 앱 이름과 아이콘을 꾸민 뒤 **`.apk` 설치 파일**을 만들어 내 스마트폰에 직접 깔아 봅니다.

### 5-1. 앱 이름과 아이콘 설정하기 (`Player Settings`)

1. 상단 메뉴 **`File > Build Profiles`** → 우측 상단 **`Player Settings`** 클릭
2. 상단 공통 영역에서 아래 항목을 입력합니다.
   - ① **`Company Name`** / **`Product Name`** : 개발자 이름과 스마트폰 홈 화면에 표시될 앱 이름 *(예: `AR Camera App`)*
   - ② **`Default Icon`** : Project 창(`Assets/`)에 넣어 둔 정사각형 PNG 이미지(`512 x 512` 권장)를 슬롯에 드래그 연결

![Player Settings — 앱 이름 및 Default Icon 설정](images/09_player_settings_icon_annotated.png)

*(참고: Android 탭의 `Icon` 섹션을 펼치면 둥근 아이콘·배경 분리용 `Adaptive Icons`도 세부 지정할 수 있지만, 기본 실습은 `Default Icon` 하나만 넣어도 충분합니다.)*

### 5-2. `.apk` 파일 빌드하기 (`File > Build Profiles`)

1. ① **`Android`** 프로필이 **`Active`** 상태인지 확인합니다. *(없으면 좌측 상단 `Add Build Profile`에서 `Android` 추가)*
2. ② **`Scene List`** 에 `Assets/Scenes/ARCameraScene.unity`가 체크되어 있는지 확인합니다.
3. ③ 우측 하단 **`Build`** 버튼을 클릭해 저장 폴더와 파일명(예: `ARCameraApp.apk`)을 입력하면 `.apk` 파일이 생성됩니다.

![Build Profiles — Android .apk 빌드](images/10_build_profiles_apk_annotated.png)

### 5-3. 스마트폰으로 `.apk` 옮겨서 설치·실행하기

1. 생성된 `ARCameraApp.apk` 파일을 **카카오톡(나에게 보내기) · 구글 드라이브 · USB 파일 복사** 등 편한 방법으로 스마트폰에 옮깁니다.
2. 스마트폰에서 `.apk` 파일을 눌러 설치합니다. *(처음 설치 시 `"출처를 알 수 없는 앱"` 안내가 뜨면 `설정 > 이 출처 허용`을 켠 뒤 설치합니다.)*
3. 홈 화면에 내가 설정한 아이콘과 이름으로 앱이 생기면 실행하고, 카메라 권한을 **`허용`** 한 뒤 **`SWITCH CAMERA`** 버튼으로 후면(`World`) ↔ 전면 거울(`User`) 전환을 확인합니다!

### ⚠️ 자주 터지는 모바일 빌드 · 설치 에러 1분 체크

| 증상                                | 원인                                 | 해결 방법                                                                               |
| :---------------------------------- | :----------------------------------- | :-------------------------------------------------------------------------------------- |
| 스마트폰에서 `.apk` 설치가 차단됨 | 보안 설정(알 수 없는 앱 설치 제한)   | 팝업의 `설정` → `이 출처 허용` 활성화 후 다시 설치                                 |
| 빌드 중 `IL2CPP / ARM64` 오류     | 2-2단계 Android 필수 설정 누락       | `Scripting Backend = IL2CPP`, `ARM64` 체크, `Minimum API Level >= 24` 확인        |
| 앱은 켜지는데 카메라가 검은 화면    | URP 피처 또는 Graphics API 설정 누락 | `Mobile_Renderer.asset`에 `AR Background Renderer Feature` 추가, `OpenGLES3` 확인 |
| "ARCore가 필요합니다" 팝업          | 기기에 ARCore 런타임 미설치          | 스마트폰 Play 스토어에서 **`Google Play Services for AR`** 설치·업데이트       |

---

## ✏️ 미니 실습

앱을 처음 켰을 때부터 **전면 카메라(거울 모드)** 로 시작하도록 에디터에서 설정해 보세요!

<details>
<summary>정답 보기</summary>

1. Hierarchy에서 `XR Origin > Camera Offset > Main Camera`를 선택합니다.
2. Inspector의 **`AR Camera Manager > Facing Direction`** 을 `World`에서 **`User`** 로 변경하면 코드 수정 없이 처음부터 전면 거울 모드로 시작합니다!

</details>

---

**다음 시간 예고**: 2강에서는 이 카메라 화면 위에 **현실의 바닥과 벽을 찾아내고(`ARPlaneManager`), 화면을 터치해 3D 큐브를 직접 올려놓는(`ARRaycastManager`)** 평면 인식 앱을 만들어 봅니다!
