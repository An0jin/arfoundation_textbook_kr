using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class ARPlanePlacementApp : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject objectPrefab;
        [SerializeField] private DeleteButton deleteButton;
        [SerializeField] private Text statusText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawned = new List<GameObject>();
        private bool isPlaneVisible = true;
        private int floorCount;
        private int wallCount;

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            deleteButton.OnClicked += ClearObjects; // 삭제 버튼 이벤트 구독
            UpdateUI();
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
            deleteButton.OnClicked -= ClearObjects; // 비활성화 시 반드시 구독 해제
        }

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
            UpdateUI();
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
                args.added[i].gameObject.SetActive(isPlaneVisible);

            floorCount = 0;
            wallCount = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp) floorCount++;
                else if (plane.alignment == PlaneAlignment.Vertical) wallCount++;
            }
            UpdateUI();
        }

        // TogglePlanesButton의 OnClick()에 연결
        public void TogglePlanes()
        {
            isPlaneVisible = !isPlaneVisible;
            foreach (ARPlane plane in planeManager.trackables)
                plane.gameObject.SetActive(isPlaneVisible);
        }

        // DeleteButton.OnClicked 이벤트가 발생하면 자동 호출
        public void ClearObjects()
        {
            for (int i = 0; i < spawned.Count; i++) Destroy(spawned[i]);
            spawned.Clear();
            UpdateUI();
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }

        private void UpdateUI()
        {
            statusText.text = "Floor: " + floorCount + " | Wall: " + wallCount + " | Placed: " + spawned.Count;
        }
    }
}
