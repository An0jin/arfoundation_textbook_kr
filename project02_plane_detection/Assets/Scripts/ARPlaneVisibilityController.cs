using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 인식된 평면의 표시 여부(On/Off)와 바닥(Floor)/벽면(Wall) 판정 개수를 관리한다.
    /// </summary>
    public class ARPlaneVisibilityController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        // 시작 시 평면을 화면에 표시한다.
        public bool IsPlaneVisible { get; private set; } = true;

        private void OnEnable()
        {
            // 새 평면이 인식될 때 호출되는 이벤트 등록
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        // 새로 생긴 평면에도 현재 표시 상태를 똑같이 적용한다.
        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
            {
                args.added[i].gameObject.SetActive(IsPlaneVisible);
            }
        }

        // 버튼 클릭 시 모든 평면을 한 번에 켜거나 끈다.
        public bool TogglePlaneVisibility()
        {
            IsPlaneVisible = !IsPlaneVisible;

            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(IsPlaneVisible);
            }

            return IsPlaneVisible;
        }

        // 바닥(수평 위쪽: HorizontalUp)으로 판정된 평면 개수를 반환한다.
        public int GetFloorCount()
        {
            int count = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp)
                {
                    count++;
                }
            }
            return count;
        }

        // 벽면(수직: Vertical)으로 판정된 평면 개수를 반환한다.
        public int GetWallCount()
        {
            int count = 0;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.Vertical)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
