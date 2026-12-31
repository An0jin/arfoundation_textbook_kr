# 4강. 페이스 트래킹 기초 (코드 0줄 — `ARFaceManager`)

> **수업 흐름**
> 1. **페이스 트래킹 원리** (`ARFaceManager` = 내 얼굴에 3D 마스크 씌워주는 컴포넌트)
> 2. **얼굴 프리팹 만들기 & 단골 실수 막기** (`AR Default Face` 프리팹화 후 원본 삭제!)
> 3. **전면 카메라 전환하기** (`ARCameraManager > Facing Direction = User`)
> 4. **Android 실기기 실행 확인** *(전면 카메라는 실기기 테스트 필수)*

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 **C# 코드를 단 한 줄도 작성하지 않고**, 전면 카메라로 내 얼굴 표정을 따라다니는 3D 얼굴 메시(`AR Default Face`) 앱을 완성합니다.

---

## 1단계. `ARFaceManager`란? — 내 얼굴에 3D 마스크 씌우기

2강의 `ARPlaneManager`가 바닥에 반투명 돗자리를 깔아 주었다면, **`ARFaceManager`** 는 **전면 카메라에 얼굴이 잡혔을 때 그 얼굴 모양에 딱 맞는 3D 마스크(`AR Default Face`)를 자동으로 씌워 주는 컴포넌트**입니다.

```mermaid
flowchart LR
    Cam["Main Camera (ARCameraManager: User)"] -->|"전면 카메라 얼굴 영상"| FM["XR Origin (ARFaceManager)"]
    FM -->|"얼굴 표정·움직임에 맞춰 자동 생성"| Face["AR Default Face.prefab (3D 얼굴 메시)"]
```

핵심 설정은 딱 2개입니다.
- **`Face Prefab`** : 얼굴이 인식되었을 때 씌워줄 3D 마스크 프리팹 (`AR Default Face.prefab`)
- **`Maximum Face Count`** : 동시에 추적할 최대 얼굴 수 *(ARCore 기준 보통 `1`)*

---

## 2단계. 씬 구성 & `AR Default Face` 프리팹화 (`Assets/Scenes/FaceTrackingScene.unity`)

1. Hierarchy 우클릭 → **`XR > AR Session`** 생성
2. Hierarchy 우클릭 → **`XR > XR Origin (Mobile AR)`** 생성
3. Hierarchy 우클릭 → **`XR > AR Default Face`** 생성 → Project 창 `Assets/Prefabs/` 폴더로 드래그해 **프리팹화**

### ⚠️ 잠깐! Hierarchy에 남아 있는 `AR Default Face` 원본은 반드시 삭제하세요!
일부 블로그 예제처럼 씬(Hierarchy)에 있는 `AR Default Face`를 그대로 `Face Prefab` 슬롯에 연결하면, 얼굴 인식 전에도 원점 `(0, 0, 0)`에 빈 오브젝트가 남아 있거나 원본을 껐을 때 모든 얼굴 메시가 같이 사라지는 버그가 생깁니다.
**반드시 `Assets/Prefabs/AR Default Face.prefab`으로 만든 뒤 Hierarchy의 원본은 지우고, 프리팹 에셋을 연결하세요!**

![FaceTrackingScene Hierarchy](images/01_face_scene_hierarchy.png)

4. `XR Origin` 선택 → `Add Component` → **`AR Face Manager`** 추가
   - ① **`Face Prefab`** : `Assets/Prefabs/AR Default Face.prefab` 드래그 연결
   - ② **`Maximum Face Count`** : `1`

![AR Face Manager Inspector](images/02_xr_origin_face_manager_annotated.png)

---

## 3단계. 전면 카메라로 방향 바꾸기 (`Facing Direction = User`)

1~3강에서는 바닥과 벽을 비추느라 후면 카메라(`World`)를 썼습니다.
하지만 페이스 트래킹은 **내 얼굴을 비춰야** 하므로 카메라 방향을 반드시 전면(`User`)으로 바꿔야 합니다!

1. `XR Origin > Camera Offset > Main Camera` 선택
2. `AR Camera Manager` 컴포넌트에서:
   - ① **`Facing Direction`** : **`User`** (전면 카메라) 선택

![Main Camera Facing Direction User](images/03_camera_facing_user_annotated.png)

---

## 4단계. Android 실기기 실행 확인 & 단골 실수 체크

- **⚠️ 주의 (실기기 테스트 필요)**: PC 에디터의 `XR Simulation`은 가상 실내(후면 카메라) 환경만 제공하므로, 실제 얼굴 인식은 **1강 5단계처럼 `.apk`로 빌드해 Android 실기기에 설치**한 뒤 전면 카메라로 얼굴을 비춰 확인합니다.
- 얼굴이 카메라에 잡히면 `AR Default Face`의 3D 메시가 입을 벌리거나 고개를 돌릴 때마다 실시간으로 따라옵니다.
- **얼굴이 안 잡힐 때 체크**:
  1. `Main Camera`의 `Facing Direction`이 `User`로 되어 있는지 확인
  2. `XR Origin`의 `AR Face Manager > Face Prefab`에 `AR Default Face.prefab`이 연결되어 있는지 확인
  3. 실내가 너무 어둡지 않은지 확인

---

## ✏️ 미니 실습

코드 한 줄 없이 **얼굴 마스크를 반투명 빨간색**으로 바꿔 보세요!

<details>
<summary>정답 보기</summary>

1. `Assets/Materials/` 폴더에 새 URP Material(`FaceMask_Red.mat`)을 만들고, `Surface Type = Transparent`, `Base Map` 색상을 반투명 빨간색으로 설정합니다.
2. `Assets/Prefabs/AR Default Face.prefab`을 열어 `Mesh Renderer > Materials` 슬롯에 방금 만든 머티리얼을 드래그해 교체하면 코드 0줄로 빨간 마스크가 적용됩니다!

</details>

---

**다음 시간 예고**: 5강에서는 이 얼굴 마스크에 **색상 버튼 UI(`ColorButton.cs`)** 를 붙여, 앱 실행 중에 버튼만 눌러 얼굴 마스크 색상을 실시간으로 바꾸는 필터 앱을 만들어 봅니다!
