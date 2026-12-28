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
        [SerializeField] private Button togglePlanesButton;
        [SerializeField] private Text togglePlanesButtonText;
        [SerializeField] private Button clearObjectsButton;
        [SerializeField] private Text statusText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private readonly List<GameObject> spawned = new List<GameObject>();
        private bool isPlaneVisible = true;
        private int floorCount;
        private int wallCount;

        private void Start()
        {
            togglePlanesButton.onClick.AddListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.AddListener(OnClickClearObjects);
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            UpdateUI();
        }

        private void OnDestroy()
        {
            togglePlanesButton.onClick.RemoveListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.RemoveListener(OnClickClearObjects);
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        private void Update()
        {
            HandlePlacementTap();
        }

        private void HandlePlacementTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;

            // 인식된 평면 다각형 내부를 터치했을 때만 배치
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

        public void OnClickTogglePlanes()
        {
            isPlaneVisible = !isPlaneVisible;
            foreach (ARPlane plane in planeManager.trackables)
                plane.gameObject.SetActive(isPlaneVisible);
            UpdateUI();
        }

        public void OnClickClearObjects()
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
            if (isPlaneVisible) togglePlanesButtonText.text = "HIDE PLANES";
            else togglePlanesButtonText.text = "SHOW PLANES";
            statusText.text = "Floor: " + floorCount + " | Wall: " + wallCount + " | Placed: " + spawned.Count;
        }
    }
}
