# 프로젝트 4: 페이스 트래킹 기초 (코드 0줄 — `ARFaceManager` & `AR Default Face`)

Unity `6000.7.0f1` (URP) + AR Foundation `6.7.1` 환경에서 **C# 코드를 한 줄도 작성하지 않고** 전면 카메라로 얼굴을 인식하고 3D 얼굴 메시(`AR Default Face`)를 씌우는 기초 페이스 트래킹 앱을 구성한다.

---

## 1. 학습 목표
- `ARFaceManager`의 `Face Prefab`과 `Maximum Face Count` 역할을 이해한다.
- Unity 공식 메뉴 `XR > AR Default Face`를 프리팹화해 연결하는 정석 절차를 익힌다.
- `ARCameraManager > Facing Direction`을 `User`(전면 카메라)로 전환하는 이유를 이해한다.

---

## 2. 핵심 AR Foundation 컴포넌트 개념

### 2.1 `ARFaceManager`
- **역할**: 전면 카메라 영상에서 사람의 얼굴을 추적하고, 인식된 얼굴마다 `Face Prefab` 인스턴스(`ARFace` 컴포넌트 포함)를 자동 생성·갱신·삭제한다.
- **`XR Origin (Mobile AR)` 오브젝트에 부착**한다.
- **주요 설정**:
  - `Face Prefab`: 얼굴에 씌울 3D 메시 프리팹 (`AR Default Face.prefab`)
  - `Maximum Face Count`: 동시에 추적할 최대 얼굴 수 (ARCore 기준 보통 `1`)

### 2.2 `AR Default Face` 프리팹화 주의사항
- `XR > AR Default Face`를 생성하면 `ARFace`, `ARFaceMeshVisualizer`, `MeshFilter`, `MeshRenderer`, `MeshCollider`가 자동 구성된다.
- **주의**: 일부 블로그 예제처럼 Hierarchy에 있는 `AR Default Face` 씬 오브젝트를 `Face Prefab` 슬롯에 직접 끌어다 놓으면, 얼굴 인식 전에도 원점 `(0, 0, 0)`에 빈 오브젝트가 남거나 씬 오브젝트를 껐을 때 모든 복제본이 비활성화되는 버그가 생긴다.
- 반드시 Project 창 **`Assets/Prefabs/AR Default Face.prefab`** 으로 프리팹화한 뒤 **Hierarchy의 원본은 삭제**하고, 프리팹 에셋을 `Face Prefab` 슬롯에 연결해야 한다.

### 2.3 전면 카메라 전환 (`ARCameraManager`)
- 페이스 트래킹은 사용자의 얼굴을 비춰야 하므로 `XR Origin > Camera Offset > Main Camera`의 **`ARCameraManager > Facing Direction`** 을 반드시 **`User`** 로 설정한다.

---

## 3. 씬 구성 (`Assets/Scenes/FaceTrackingScene.unity` — 코드 0줄)

1. Hierarchy 우클릭 → **`XR > AR Session`** 생성
2. Hierarchy 우클릭 → **`XR > XR Origin (Mobile AR)`** 생성
3. Hierarchy 우클릭 → **`XR > AR Default Face`** 생성 → `Assets/Prefabs/`로 드래그해 프리팹화 → **Hierarchy 원본 삭제**

![FaceTrackingScene Hierarchy](images/01_face_scene_hierarchy.png)

4. `XR Origin` 선택 → `Add Component` → **`AR Face Manager`** 추가
   - ① **`Face Prefab`**: `Assets/Prefabs/AR Default Face.prefab` 연결
   - ② **`Maximum Face Count`**: `1`

![AR Face Manager Inspector](images/02_xr_origin_face_manager_annotated.png)

5. `XR Origin > Camera Offset > Main Camera` 선택 → `AR Camera Manager`
   - ① **`Facing Direction`**: **`User`** (전면 카메라)로 변경

![Main Camera Facing Direction User](images/03_camera_facing_user_annotated.png)

---

## 4. 테스트 방법 (Android 실기기)
- **주의**: 에디터 `XR Simulation`은 가상 실내(후면 카메라) 환경만 제공하므로, 실제 얼굴 인식은 **Android 실기기(Build And Run)** 에서 전면 카메라로 얼굴을 비춰 확인한다.
- 얼굴이 카메라에 잡히면 `AR Default Face`의 3D 메시가 얼굴 표정·움직임에 맞춰 실시간으로 따라다닌다.
