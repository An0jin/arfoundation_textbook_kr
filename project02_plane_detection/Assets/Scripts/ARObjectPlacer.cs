using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 화면 터치(또는 마우스 클릭) 위치로 AR Raycast를 쏴서 인식된 평면 위에 3D 오브젝트를 배치한다.
    /// </summary>
    public class ARObjectPlacer : MonoBehaviour
    {
        // 현실 평면과의 교차점을 계산하는 AR Foundation 컴포넌트
        [SerializeField] private ARRaycastManager raycastManager;

        // 터치한 평면 위에 생성할 3D 오브젝트 프리팹
        [SerializeField] private GameObject objectPrefab;

        // 매 프레임 새 리스트를 만들지 않도록(GC 방지) Raycast 결과를 재사용하는 리스트
        private readonly List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();

        // 씬에 배치한 오브젝트들을 일괄 삭제하기 위해 보관하는 리스트
        private readonly List<GameObject> spawnedObjects = new List<GameObject>();

        // 현재까지 배치된 오브젝트 개수
        public int PlacedCount
        {
            get { return spawnedObjects.Count; }
        }

        private void Update()
        {
            // Pointer.current는 모바일 터치와 에디터 마우스 클릭을 모두 지원한다.
            Pointer pointer = Pointer.current;
            if (pointer == null)
            {
                return;
            }

            // 화면을 막 누른 프레임에만 배치 시도
            if (!pointer.press.wasPressedThisFrame)
            {
                return;
            }

            // UI 버튼을 누른 경우에는 3D 오브젝트를 배치하지 않는다.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector2 touchPosition = pointer.position.ReadValue();
            TryPlaceObject(touchPosition);
        }

        /// <summary>
        /// 화면 좌표로 AR Raycast를 발사해 인식된 평면 다각형 내부에 맞으면 프리팹을 생성한다.
        /// </summary>
        private void TryPlaceObject(Vector2 screenPosition)
        {
            // TrackableType.PlaneWithinPolygon: 실제 인식된 평면 경계 안쪽만 히트로 인정한다.
            bool hit = raycastManager.Raycast(screenPosition, raycastHits, TrackableType.PlaneWithinPolygon);
            if (!hit)
            {
                return;
            }

            // 가장 가까운 첫 번째 교차점의 위치와 회전을 가져온다.
            Pose hitPose = raycastHits[0].pose;
            GameObject created = Instantiate(objectPrefab, hitPose.position, hitPose.rotation);
            spawnedObjects.Add(created);
        }

        /// <summary>
        /// 지금까지 배치한 모든 3D 오브젝트를 씬에서 삭제한다.
        /// </summary>
        public void ClearAllPlacedObjects()
        {
            for (int i = 0; i < spawnedObjects.Count; i++)
            {
                if (spawnedObjects[i] != null)
                {
                    Destroy(spawnedObjects[i]);
                }
            }

            spawnedObjects.Clear();
        }
    }
}
