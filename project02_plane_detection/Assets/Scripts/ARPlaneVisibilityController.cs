using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 인식된 평면의 표시 여부(On/Off)와 바닥(Floor)/벽면(Wall) 판정 개수를 관리한다.
    /// 평면이 변경될 때(trackablesChanged)만 개수를 다시 세어 매 프레임 순회를 방지한다.
    /// </summary>
    public class ARPlaneVisibilityController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;

        public bool IsPlaneVisible { get; private set; } = true;
        public int FloorCount { get; private set; }
        public int WallCount { get; private set; }

        private void OnEnable()
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
            RecalculatePlaneCounts();
        }

        private void OnDisable()
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        // 평면이 추가·수정·삭제될 때만 호출된다.
        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            for (int i = 0; i < args.added.Count; i++)
            {
                args.added[i].gameObject.SetActive(IsPlaneVisible);
            }

            RecalculatePlaneCounts();
        }

        public bool TogglePlaneVisibility()
        {
            IsPlaneVisible = !IsPlaneVisible;

            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(IsPlaneVisible);
            }

            return IsPlaneVisible;
        }

        // 바닥(HorizontalUp)과 벽면(Vertical) 개수를 이벤트 시점에만 갱신한다.
        private void RecalculatePlaneCounts()
        {
            int floors = 0;
            int walls = 0;

            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.alignment == PlaneAlignment.HorizontalUp)
                {
                    floors++;
                }
                else if (plane.alignment == PlaneAlignment.Vertical)
                {
                    walls++;
                }
            }

            FloorCount = floors;
            WallCount = walls;
        }
    }
}
