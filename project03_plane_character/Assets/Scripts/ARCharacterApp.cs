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
        [SerializeField] private Text statusText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private Player currentPlayer;

        private void Start()
        {
            statusText.text = "Tap floor to spawn player";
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
                statusText.text = "Wall detected - Tap FLOOR only";
                return;
            }

            currentPlayer = Instantiate(playerPrefab, hits[0].pose.position, Quaternion.identity);
            statusText.text = "Player Spawned";
        }

        // MoveButton에서 호출
        public void MovePlayer(Vector2 direction)
        {
            if (currentPlayer != null) currentPlayer.StartMove(direction.x, direction.y);
        }

        // DeleteButton에서 호출
        public void DeletePlayer()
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
