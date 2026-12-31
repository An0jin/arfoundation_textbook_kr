using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class ObjectPlacer : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;

        public event Action<int> OnPlacedCountChanged;

        private List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private List<GameObject> spawned = new List<GameObject>();

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Vector2 tapPos = pointer.position.ReadValue();
            if (tapPos.y < Screen.height * 0.2f) return; // ponytail: assumes UI is in bottom 20%; use EventSystem if UI moves

            if (!raycastManager.Raycast(tapPos, hits, TrackableType.PlaneWithinPolygon)) return;

            Pose pose = hits[0].pose;
            spawned.Add(Instantiate(objectPrefab, pose.position, pose.rotation));
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }

        public void ClearObjects()
        {
            for (int i = 0; i < spawned.Count; i++) Destroy(spawned[i]);
            spawned.Clear();
            OnPlacedCountChanged?.Invoke(spawned.Count);
        }
    }
}
