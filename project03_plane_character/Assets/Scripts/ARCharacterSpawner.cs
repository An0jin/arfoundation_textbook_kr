using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 바닥(HorizontalUp) 평면을 터치했을 때만 Player 1마리를 배치하고 삭제한다.
    /// </summary>
    public class ARCharacterSpawner : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private Player playerPrefab;

        private readonly List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();

        public Player CurrentPlayer { get; private set; }
        public string LastMessage { get; private set; } = "Tap floor to spawn player";

        private void Update()
        {
            if (CurrentPlayer != null) return;

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            if (IsPointerOverUI()) return;

            TrySpawnOnFloor(pointer.position.ReadValue());
        }

        private bool IsPointerOverUI()
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            // Android/iOS 터치스크린에서는 touchId를 넘겨야 UI 버튼 뒤 바닥 터치를 막을 수 있다.
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                int touchId = Touchscreen.current.primaryTouch.touchId.ReadValue();
                return EventSystem.current.IsPointerOverGameObject(touchId);
            }

            return EventSystem.current.IsPointerOverGameObject();
        }

        private void TrySpawnOnFloor(Vector2 screenPosition)
        {
            if (!raycastManager.Raycast(screenPosition, raycastHits, TrackableType.PlaneWithinPolygon))
            {
                return;
            }

            ARPlane hitPlane = raycastHits[0].trackable as ARPlane;
            if (hitPlane == null) return;

            if (hitPlane.alignment != PlaneAlignment.HorizontalUp)
            {
                LastMessage = "Wall detected - Tap FLOOR only";
                return;
            }

            Pose hitPose = raycastHits[0].pose;
            CurrentPlayer = Instantiate(playerPrefab, hitPose.position, Quaternion.identity);
            LastMessage = "Player Spawned";
        }

        public void DeletePlayer()
        {
            if (CurrentPlayer != null)
            {
                Destroy(CurrentPlayer.gameObject);
                CurrentPlayer = null;
                LastMessage = "Player Deleted - Tap floor";
            }
        }
    }
}
