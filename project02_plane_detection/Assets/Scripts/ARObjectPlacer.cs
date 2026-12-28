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
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;

        private readonly List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawnedObjects = new List<GameObject>();

        public int PlacedCount
        {
            get { return spawnedObjects.Count; }
        }

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }

            // 모바일 실기기 터치 ID까지 고려해 UI 버튼 위 터치를 정확히 차단한다.
            if (IsPointerOverUI())
            {
                return;
            }

            Vector2 touchPosition = pointer.position.ReadValue();
            TryPlaceObject(touchPosition);
        }

        private bool IsPointerOverUI()
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            // Android/iOS 터치스크린에서는 primaryTouch의 touchId를 넘겨야 UI 뒤 바닥 터치를 막을 수 있다.
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                int touchId = Touchscreen.current.primaryTouch.touchId.ReadValue();
                return EventSystem.current.IsPointerOverGameObject(touchId);
            }

            return EventSystem.current.IsPointerOverGameObject();
        }

        private void TryPlaceObject(Vector2 screenPosition)
        {
            bool hit = raycastManager.Raycast(screenPosition, raycastHits, TrackableType.PlaneWithinPolygon);
            if (!hit)
            {
                return;
            }

            Pose hitPose = raycastHits[0].pose;
            GameObject created = Instantiate(objectPrefab, hitPose.position, hitPose.rotation);
            spawnedObjects.Add(created);
        }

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
