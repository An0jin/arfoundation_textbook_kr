# 프로젝트 1: AR Foundation 환경 구축 및 AR 카메라 앱 (Android 빌드 포함)

Unity `6000.7.0f1` (URP) 환경에서 AR Foundation `6.7.1`과 Google ARCore XR Plugin `6.7.1`을 설치하고, **화면 캡처(UI 숨김 처리 + 로컬 저장 + 썸네일 미리보기)**와 **전/후면 카메라 전환** 기능을 갖춘 첫 번째 AR 모바일 앱을 빌드한다.

---

## 1. 학습 목표

- Unity 6 (`6000.7.0f1`) URP 프로젝트에 AR Foundation 6.x 및 ARCore XR Plugin을 설치한다.
- URP `ARBackgroundRendererFeature`와 `XR Plug-in Management` 설정을 완료한다.
- `ARSession`과 `XROrigin (Mobile AR)` 구조를 이해한다. *(구버전 AR Foundation 4.x의 `ARSessionOrigin`은 폐기되어 Unity 6에서 `XROrigin`으로 통합되었다.)*
- `ARCameraManager`를 이용해 전/후면 카메라를 전환하고, UI를 제외한 AR 화면을 PNG로 캡처·저장한다.
- Android(IL2CPP, ARM64, OpenGLES3) 빌드 설정을 구성한다.

---

## 2. 패키지 설치

### 2.1 Package Manager 열기

상단 메뉴에서 **`Window > Package Management > Package Manager`**를 클릭한다.
*(Unity 2022 이하의 `Window > Package Manager`에서 Unity 6.1+부터 `Package Management` 하위 메뉴로 이동했다.)*

![Package Manager 진입 메뉴](images/00_open_package_manager_menu_annotated.jpg)

### 2.2 AR Foundation 설치

1. 좌측 사이드바에서 **`Sources > Unity Registry`**를 선택한다.
2. 검색창에 **`AR Foundation`**을 입력하고 선택한다.
3. 우측 상세 패널에서 **`Install`** 버튼을 클릭한다. (`6.7.1` 기준 `XR Core Utilities`, `XR Plugin Management`가 자동 설치된다.)

![AR Foundation 설치 화면](images/01_arfoundation_install_annotated.jpg)

### 2.3 Google ARCore XR Plugin 설치

1. 같은 **`Unity Registry`** 탭에서 **`ARCore`**를 검색한다.
2. **`Google ARCore XR Plugin`** (`6.7.1`)을 선택하고 **`Install`**을 클릭한다.

![Google ARCore XR Plugin 설치 화면](images/02_arcore_install_annotated.png)

### 2.4 설치 결과 확인

좌측 **`Project > All Packages`** 탭에서 `AR Foundation 6.7.1`, `Google ARCore XR Plugin 6.7.1`, `XR Core Utilities 6.0.0`, `XR Plugin Management 6.0.0`이 모두 설치되었는지 확인한다.

![설치 완료 패키지 목록](images/03_packages_installed.png)

---

## 3. XR Plug-in Management 및 URP 설정

### 3.1 XR Plug-in Management 활성화

**`Edit > Project Settings > XR Plug-in Management`**에서 아래 로더를 활성화한다.

- **Android 탭**: `Google ARCore` 체크 (실기기 실행용)
- **Windows/Mac/Linux 탭**: `XR Simulation` 체크 (에디터 Play Mode 테스트용)

![XR Plug-in Management 설정](images/04_xr_plugin_management_annotated.jpg)

### 3.2 URP `ARBackgroundRendererFeature` 추가

URP 환경에서는 카메라 배경 렌더링 피처를 등록해야 실기기에서 카메라 영상이 검게 나오지 않는다.

1. `Assets/Settings/Mobile_Renderer.asset` (및 에디터용 `PC_Renderer.asset`) 선택
2. Inspector 하단 **`Add Renderer Feature > AR Background Renderer Feature`** 추가

![URP ARBackgroundRendererFeature 설정](images/05_urp_ar_background_feature_annotated.png)

### 3.3 Android 모바일 빌드 필수 설정

**`File > Build Profiles`**에서 플랫폼을 **Android**로 전환(`Switch Platform`)한 뒤, **`Player Settings > Android > Other Settings`**를 아래 값으로 맞춘다.

| 항목                           | 설정값                                                             | 이유                                  |
| ------------------------------ | ------------------------------------------------------------------ | ------------------------------------- |
| **Graphics APIs**        | `OpenGLES3` (Auto Graphics API 해제)                             | ARCore 카메라 텍스처 호환성 확보      |
| **Minimum API Level**    | `Android 7.0 'Nougat' (API level 24)` 이상 (본 프로젝트: API 26) | ARCore 최소 요구 사양                 |
| **Scripting Backend**    | `IL2CPP`                                                         | 64비트(ARM64) 빌드 필수 조건          |
| **Target Architectures** | `ARM64` 체크                                                     | Google Play 및 최신 Android 기기 필수 |

---

## 4. 핵심 AR Foundation 오브젝트 및 API 개념

씬을 구성하고 코드를 작성하기 전에, AR Foundation의 기본 축이 되는 오브젝트와 컴포넌트의 역할을 먼저 이해해야 한다.

### 4.1 `XR > AR Session` (`ARSession` 컴포넌트)

- **역할**: AR 경험 전체의 **생명주기(Lifecycle)와 트래킹 상태**를 관리하는 전역 컨트롤러다. 씬에 보통 1개만 배치한다.
- **주요 동작**:
  - 기기의 AR 지원 여부 확인 (`CheckingAvailability`), AR 세션 초기화 및 실행 (`SessionTracking`), 일시 정지/재개 관리
  - `ARSession` 컴포넌트를 비활성화(`enabled = false`)하면 AR 트래킹 자체가 멈춘다.
  - **`arSession.Reset()`**: 현재까지 인식한 공간 데이터(평면, 특징점 등)를 초기화하고 트래킹을 처음부터 다시 시작한다. 전/후면 카메라 전환 시 트래킹 모드를 안전하게 재설정하기 위해 호출한다.
- 함께 붙는 `ARInputManager`는 기기의 센서·위치 추적 입력을 Unity XR 서브시스템에 공급한다.

### 4.2 `XR > XR Origin (Mobile AR)`

- **역할**: 현실 세계의 좌표계(트래킹 공간)를 **Unity 월드 좌표계로 변환하는 기준점(원점)**이다. *(AR Foundation 4.x의 `ARSessionOrigin`이 Unity 6 / AR Foundation 5+에서 `XROrigin`으로 통합·대체되었다.)*
- **기본 계층 구조**:
  - **`XR Origin (Mobile AR)`** (`XROrigin` 컴포넌트): 트래킹 원점 및 앞으로 추가할 `ARPlaneManager`, `ARRaycastManager` 같은 AR 매니저들이 부착되는 루트
  - **`Camera Offset`**: 카메라의 기준 높이·오프셋을 보정하는 중간 컨테이너
  - **`Main Camera`**: 실제 모바일 화면을 렌더링하는 카메라. 아래 3개 컴포넌트가 자동 부착된다.
    - `TrackedPoseDriver (Input System)`: 스마트폰의 실제 이동·회전값(6DoF Pose)을 매 프레임 `Main Camera`의 Transform에 반영
    - `ARCameraManager`: 기기 카메라 하드웨어 제어 및 프레임 데이터 제공
    - `ARCameraBackground`: `ARCameraManager`가 받아온 실제 카메라 영상을 Unity 배경으로 렌더링 (URP `ARBackgroundRendererFeature`와 함께 동작)

### 4.3 `ARCameraManager`

- **역할**: 모바일 기기의 **물리 카메라 하드웨어와 AR Foundation을 연결하는 관리자**다.
- **주요 기능**:
  - 전/후면 카메라 방향 전환 (`requestedFacingDirection`)
  - 자동 초점(`autoFocusRequested`), 조명 추정 모드(`requestedLightEstimation`) 설정
  - 매 카메라 프레임 수신 이벤트(`frameReceived`) 및 CPU 이미지 추출(`TryAcquireLatestCpuImage`)

### 4.4 `requestedFacingDirection`과 `CameraFacingDirection` 열거형

- **`requestedFacingDirection`**: 개발자가 *"어느 쪽 카메라를 쓰고 싶다"*고 AR 서브시스템에 **요청(Request)**하는 프로퍼티다.
  - 반대로 **`currentFacingDirection`**은 실제 기기에서 **현재 활성화된 카메라 방향**을 읽기 전용으로 반환한다. (하드웨어 전환은 비동기이며 기기에 따라 요청이 거절될 수 있어 `requested`와 `current`가 분리되어 있다.)
- **`CameraFacingDirection` 열거형 값**:

| 값                              | 의미                                                    | 주요 용도                                                |
| ------------------------------- | ------------------------------------------------------- | -------------------------------------------------------- |
| `CameraFacingDirection.None`  | 방향 미지정 (초기값/알 수 없음)                         | 아직 방향이 결정되지 않았거나 지정하지 않을 때           |
| `CameraFacingDirection.World` | **후면 카메라** (사용자 반대쪽, 현실 세계를 향함) | 평면 인식, 오브젝트 배치, 이미지 트래킹 등 일반 AR       |
| `CameraFacingDirection.User`  | **전면 카메라** (사용자 얼굴을 향함)              | 셀카 촬영, 페이스 트래킹(`ARFaceManager`) 및 얼굴 필터 |

---

## 5. AR 카메라 앱 씬 구성

씬 경로: `Assets/Scenes/ARCameraScene.unity`

### 5.1 Hierarchy 구성

1. Hierarchy 우클릭 → **`XR > AR Session`** 생성
2. Hierarchy 우클릭 → **`XR > XR Origin (Mobile AR)`** 생성 (`Main Camera`에 `ARCameraManager`, `ARCameraBackground`, `TrackedPoseDriver` 자동 포함)
3. UI `CameraUICanvas` 구성 (`CanvasScaler`: `1080 x 1920`, `Scale With Screen Size`)
   - 상단 `StatusPanel / StatusText`: 현재 AR 세션 상태 및 카메라 방향 표시
   - 하단 중앙 `CaptureButton`: 화면 캡처 버튼
   - 하단 우측 `SwitchCameraButton`: 전/후면 카메라 전환 버튼
   - 하단 좌측 `PreviewThumbnail` (`RawImage`): 방금 촬영한 사진 미리보기
4. `ARCameraApp` 오브젝트에 단일 책임 원칙(SRP)으로 분리된 3개 스크립트(`ARCameraSwitcher`, `ARPhotoCapturer`, `ARCameraUIController`) 부착 및 참조 연결

![씬 Hierarchy 구성](images/06_scene_hierarchy.png)

![Game View UI 레이아웃](images/07_game_view_ui.png)

---

## 6. 핵심 스크립트 구조 (단일 책임 원칙, SRP)

하나의 클래스에 카메라 제어·파일 저장·UI 처리를 모두 몰아넣지 않고, 역할별로 3개 클래스로 분리한다.

| 스크립트                                   | 책임                                                                | 의존 대상                          |
| ------------------------------------------ | ------------------------------------------------------------------- | ---------------------------------- |
| `Assets/Scripts/ARCameraSwitcher.cs`     | 전/후면 카메라 전환 및 `ARSession.Reset()`                        | `ARSession`, `ARCameraManager` |
| `Assets/Scripts/ARPhotoCapturer.cs`      | 화면 캡처, PNG 저장, 이전 `Texture2D` 메모리 해제                 | `ScreenCapture`, `System.IO`   |
| `Assets/Scripts/ARCameraUIController.cs` | 버튼 입력 연결, 캡처 중 `Canvas` 숨김, 상태 텍스트 및 썸네일 표시 | UI 컴포넌트, 위 2개 컨트롤러       |

### 핵심 구현 포인트

1. **UI 제외 캡처**: `ARCameraUIController`가 `uiCanvas.enabled = false`로 숨긴 뒤 `ARPhotoCapturer.CaptureAndSave()` 코루틴(`WaitForEndOfFrame` + `ScreenCapture.CaptureScreenshotAsTexture()`)을 실행하고, 종료 직후 `uiCanvas.enabled = true`로 복구한다.
2. **네이티브 메모리 누수 방지**: `ARPhotoCapturer`가 직전 `Texture2D`를 보관하고, 새 사진 교체 시와 `OnDestroy()`에서 `Destroy(LastPhoto)`를 호출한다.
3. **전/후면 카메라 전환**: `ARCameraSwitcher`가 `requestedFacingDirection`을 `World` ↔ `User`로 전환한 뒤 `arSession.Reset()`을 호출해 AR 서브시스템을 재초기화한다.
4. **Android 13+ 권한 충돌 회피**: `Application.persistentDataPath/Captures/`에 PNG를 저장하여 구형 외부 저장소 권한(`WRITE_EXTERNAL_STORAGE`) 오류를 방지한다.

### 6.1 `ARCameraSwitcher.cs`

```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    /// <summary>
    /// AR 카메라의 전/후면 전환만 담당한다.
    /// </summary>
    public class ARCameraSwitcher : MonoBehaviour
    {
        // AR 세션 전체의 트래킹 생명주기를 제어하는 컴포넌트
        [SerializeField] private ARSession arSession;

        // 기기의 물리 카메라(전/후면 방향, 자동 초점 등)를 제어하는 컴포넌트
        [SerializeField] private ARCameraManager arCameraManager;

        /// <summary>
        /// 현재 요청된 카메라 방향을 확인하여 전/후면을 반대로 전환하고, 전환된 방향을 반환한다.
        /// </summary>
        public CameraFacingDirection ToggleFacingDirection()
        {
            // 현재 전면(User) 카메라 상태라면 후면(World) 카메라로 전환 요청
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
            }
            // 후면(World) 또는 미지정(None) 상태라면 전면(User) 카메라로 전환 요청
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
            }

            // 카메라 방향 변경 시 기존 공간 트래킹 데이터를 비우고 AR 세션을 재초기화한다.
            arSession.Reset();

            return arCameraManager.requestedFacingDirection;
        }
    }
}
```

### 6.2 `ARPhotoCapturer.cs`

```csharp
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 현재 화면 캡처, PNG 파일 저장 및 캡처 텍스처 메모리 해제를 담당한다.
    /// </summary>
    public class ARPhotoCapturer : MonoBehaviour
    {
        // 가장 최근에 촬영한 텍스처 (UI 미리보기에서 읽기 전용으로 참조)
        public Texture2D LastPhoto { get; private set; }

        // 가장 최근에 저장된 파일 이름 (UI 상태 표시용)
        public string LastFileName { get; private set; }

        private void OnDestroy()
        {
            // Texture2D는 C# GC가 자동 해제하지 않으므로 오브젝트 파괴 시 직접 해제한다.
            if (LastPhoto != null)
            {
                Destroy(LastPhoto);
            }
        }

        /// <summary>
        /// 현재 프레임 렌더링이 끝난 시점에 화면을 캡처해 앱 전용 저장소에 PNG로 저장한다.
        /// </summary>
        public IEnumerator CaptureAndSave()
        {
            // 모든 카메라와 렌더링이 완료되는 프레임 끝까지 대기해야 빈 화면이 찍히지 않는다.
            yield return new WaitForEndOfFrame();

            // 현재 화면 버퍼를 Texture2D로 캡처한다.
            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();

            // Android 13+ 권한 충돌이 없는 앱 전용 경로(persistentDataPath) 아래 Captures 폴더 생성
            string folderPath = Path.Combine(Application.persistentDataPath, "Captures");
            Directory.CreateDirectory(folderPath);

            // 현재 시각 기반의 고유 파일명으로 PNG 바이트 인코딩 후 디스크에 저장
            string fileName = "AR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            string filePath = Path.Combine(folderPath, fileName);
            File.WriteAllBytes(filePath, photo.EncodeToPNG());

            // 직전 캡처 텍스처가 남아 있다면 메모리 누수 방지를 위해 먼저 해제한다.
            if (LastPhoto != null)
            {
                Destroy(LastPhoto);
            }

            LastPhoto = photo;
            LastFileName = fileName;
        }
    }
}
```

### 6.3 `ARCameraUIController.cs`

```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 버튼 입력과 화면 UI(상태 텍스트, 미리보기, 캡처 중 캔버스 숨김)만 담당한다.
    /// </summary>
    public class ARCameraUIController : MonoBehaviour
    {
        [Header("Controllers")]
        // 카메라 전환 기능 담당 컴포넌트
        [SerializeField] private ARCameraSwitcher cameraSwitcher;

        // 화면 캡처 및 PNG 저장 기능 담당 컴포넌트
        [SerializeField] private ARPhotoCapturer photoCapturer;

        [Header("UI References")]
        // 촬영 순간 UI 버튼이 사진에 찍히지 않도록 일시 숨김 처리할 캔버스
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private Button captureButton;
        [SerializeField] private Button switchCameraButton;
        [SerializeField] private RawImage previewThumbnail;
        [SerializeField] private Text statusText;

        private void Start()
        {
            // 버튼 클릭 이벤트에 각각의 처리 메서드를 연결한다.
            captureButton.onClick.AddListener(OnClickCapture);
            switchCameraButton.onClick.AddListener(OnClickSwitchCamera);

            // 촬영 전에는 미리보기 썸네일을 숨겨둔다.
            previewThumbnail.gameObject.SetActive(false);
        }

        /// <summary>
        /// 전/후면 전환 버튼 클릭 시 호출된다.
        /// </summary>
        public void OnClickSwitchCamera()
        {
            CameraFacingDirection current = cameraSwitcher.ToggleFacingDirection();

            if (current == CameraFacingDirection.User)
            {
                statusText.text = "Camera: Front (User)";
            }
            else
            {
                statusText.text = "Camera: Rear (World)";
            }
        }

        /// <summary>
        /// 촬영 버튼 클릭 시 캡처 시퀀스 코루틴을 시작한다.
        /// </summary>
        public void OnClickCapture()
        {
            StartCoroutine(CaptureSequence());
        }

        /// <summary>
        /// UI 숨김 -> 캡처 및 저장 대기 -> UI 복구 -> 썸네일 및 상태 텍스트 갱신 순서로 실행한다.
        /// </summary>
        private IEnumerator CaptureSequence()
        {
            // 촬영 직전 UI를 숨겨 버튼이 사진에 포함되지 않게 한다.
            uiCanvas.enabled = false;

            // ARPhotoCapturer의 캡처·저장 코루틴이 끝날 때까지 대기한다.
            yield return StartCoroutine(photoCapturer.CaptureAndSave());

            // 캡처가 끝나면 UI를 즉시 다시 표시한다.
            uiCanvas.enabled = true;

            // 저장된 사진을 좌하단 썸네일에 표시하고 파일명을 상태바에 출력한다.
            previewThumbnail.texture = photoCapturer.LastPhoto;
            previewThumbnail.gameObject.SetActive(true);
            statusText.text = "Saved: " + photoCapturer.LastFileName;
        }
    }
}
```
