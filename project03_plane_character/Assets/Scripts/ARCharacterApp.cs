using System.Collections.Generic;
using UnityEngine;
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

        private List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private Player currentPlayer;

        private void Start()
        {
            statusText.text = "Tap floor to spawn player";
        }

        private void Update()
        {
            if (currentPlayer != null) return;

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Vector2 tapPos = pointer.position.ReadValue();
            if (tapPos.y < Screen.height * 0.2f) return; // ponytail: assumes UI is in bottom 20%; use EventSystem if UI moves

            if (!raycastManager.Raycast(tapPos, hits, TrackableType.PlaneWithinPolygon)) return;

            ARPlane plane = hits[0].trackable as ARPlane;
            if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp)
            {
                statusText.text = "Wall detected - Tap FLOOR only";
                return;
            }

            currentPlayer = Instantiate(playerPrefab, hits[0].pose.position, Quaternion.identity);
            statusText.text = "Player Spawned";
        }

        public void MovePlayer(Vector2 direction)
        {
            if (currentPlayer != null) currentPlayer.Move(direction.x, direction.y);
        }

        public void DeletePlayer()
        {
            if (currentPlayer == null) return;
            Destroy(currentPlayer.gameObject);
            currentPlayer = null;
            statusText.text = "Player Deleted - Tap floor";
        }
    }
}
