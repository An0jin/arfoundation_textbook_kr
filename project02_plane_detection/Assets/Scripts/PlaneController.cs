using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    public class PlaneController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        // 바닥(floor), 벽(wall) 개수가 바뀔 때 구독자에게 알림
        public event Action<int, int> OnPlaneCountChanged;

        private bool isPlaneVisible = true;

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
                args.added[i].gameObject.SetActive(isPlaneVisible);

            int floorCount = 0;
            int wallCount = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp) floorCount++;
                else if (plane.alignment == PlaneAlignment.Vertical) wallCount++;
            }

            OnPlaneCountChanged?.Invoke(floorCount, wallCount);
        }

        // TogglePlanesButton의 Inspector OnClick()에 연결
        public void TogglePlanes()
        {
            isPlaneVisible = !isPlaneVisible;
            foreach (ARPlane plane in planeManager.trackables)
                plane.gameObject.SetActive(isPlaneVisible);
        }
    }
}
