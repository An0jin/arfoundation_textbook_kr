# Unity 6 AR Foundation 실전 교재 (15주차)

Unity `6000.7.0f1` (URP + AR Foundation 6.x) 기반의 15주차 AR 앱 개발 교재 리포지토리입니다.

## 개발 환경
- **Unity Editor**: `6000.7.0f1` (Android Build Support, Android SDK & NDK Tools, OpenJDK)
- **Render Pipeline**: Universal Render Pipeline (URP)
- **AR Framework**: AR Foundation `6.x` (`XROrigin` + `trackablesChanged` + New Input System)

## 사용 방법
각 주차 폴더(`project01_...` ~ `project15_...`)는 독립된 Unity 프로젝트입니다.
디스크 용량 절약을 위해 전체 폴더를 한 번에 열지 말고, **실습할 주차 폴더만 Unity Hub에서 추가하여 열어주세요.**

## 15주차 목차

| 주차 | 프로젝트 폴더 | 주제 |
|---|---|---|
| 01 | `project01_setup/` | AR Foundation 설치, Android 빌드 설정 및 AR 카메라 앱 (캡처 + 전/후면 전환) |
| 02 | `project02_plane_detection/` | 평면 인식(`ARPlaneManager`) 및 AR Raycast 기본 오브젝트 배치 |
| 03 | `project03_plane_character/` | 평면 인식 심화: 바닥 조건 캐릭터 배치·삭제·UI 이동 및 벽 충돌 정지 |
| 04 | `project04_ar_ruler/` | AR 거리 측정 앱 (Raycast + LineRenderer + 실시간 길이 계산) |
| 05 | `project05_anchors/` | AR Anchor 기반 공간 고정 및 드리프트 대응 |
| 06 | `project06_image_tracking/` | 마커 기반 이미지 트래킹 (AR 전시·도슨트 앱) |
| 07 | `project07_face_tracking/` | 전면 카메라 페이스 트래킹 및 필터 제작 |
| 08 | `project08_midterm_app/` | 중간 종합 실습 (AR 인테리어 배치 앱) |
| 09 | `project09_light_estimation/` | 실시간 조명 추정 및 그림자 합성 |
| 10 | `project10_occlusion/` | 깊이(Depth) 기반 오클루전 가림 처리 |
| 11 | `project11_environment_probes/` | 환경 프로브와 PBR 반사 합성 |
| 12 | `project12_xri_interaction/` | XR Interaction Toolkit 기반 AR 인터랙션 |
| 13 | `project13_camera_image/` | 카메라 CPU 이미지 추출 및 비전 연동 기초 |
| 14 | `project14_optimization/` | 모바일 AR 성능 프로파일링 및 트래킹 유실 UX |
| 15 | `project15_final_project/` | 최종 종합 프로젝트 및 릴리즈 배포 |
