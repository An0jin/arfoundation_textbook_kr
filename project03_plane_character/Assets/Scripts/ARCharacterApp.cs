using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class ARCharacterApp : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private Player playerPrefab;
        [SerializeField] private Button upButton;
        [SerializeField] private Button downButton;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;
        [SerializeField] private Button deleteButton;
        [SerializeField] private Text statusText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private Player currentPlayer;

        private void Start()
        {
            upButton.onClick.AddListener(OnClickUp);
            downButton.onClick.AddListener(OnClickDown);
            leftButton.onClick.AddListener(OnClickLeft);
            rightButton.onClick.AddListener(OnClickRight);
            deleteButton.onClick.AddListener(OnClickDelete);
            statusText.text = "Tap floor to spawn player";
        }

        private void OnDestroy()
        {
            upButton.onClick.RemoveListener(OnClickUp);
            downButton.onClick.RemoveListener(OnClickDown);
            leftButton.onClick.RemoveListener(OnClickLeft);
            rightButton.onClick.RemoveListener(OnClickRight);
            deleteButton.onClick.RemoveListener(OnClickDelete);
        }

        private void Update()
        {
            if (currentPlayer == null) TrySpawnOnFloor();
        }

        private void TrySpawnOnFloor()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            ARPlane plane = hits[0].trackable as ARPlane;
            if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp)
            {
                statusText.text = "Wall detected - Tap FLOOR only"; // 바닥만 배치 허용
                return;
            }

            currentPlayer = Instantiate(playerPrefab, hits[0].pose.position, Quaternion.identity);
            statusText.text = "Player Spawned";
        }

        public void OnClickUp() { if (currentPlayer != null) currentPlayer.StartMove(0f, 1f); }
        public void OnClickDown() { if (currentPlayer != null) currentPlayer.StartMove(0f, -1f); }
        public void OnClickLeft() { if (currentPlayer != null) currentPlayer.StartMove(-1f, 0f); }
        public void OnClickRight() { if (currentPlayer != null) currentPlayer.StartMove(1f, 0f); }

        public void OnClickDelete()
        {
            if (currentPlayer == null) return;
            Destroy(currentPlayer.gameObject);
            currentPlayer = null;
            statusText.text = "Player Deleted - Tap floor";
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
