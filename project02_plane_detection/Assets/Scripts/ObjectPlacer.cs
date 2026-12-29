using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class ObjectPlacer : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;

        // 배치된 오브젝트 개수가 바뀔 때 구독자에게 알림
        public event Action<int> OnPlacedCountChanged;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawned = new List<GameObject>();

        private void Update()
        {
            HandleTap();
        }

        private void HandleTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            Pose pose = hits[0].pose;
            spawned.Add(Instantiate(objectPrefab, pose.position, pose.rotation));
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }

        // ClearObjectsButton의 Inspector OnClick()에 연결
        public void ClearObjects()
        {
            for (int i = 0; i < spawned.Count; i++) Destroy(spawned[i]);
            spawned.Clear();
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
