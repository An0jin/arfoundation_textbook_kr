using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 평면 표시 토글 버튼, 배치 초기화 버튼, 상태 텍스트 UI만 담당한다.
    /// 수치가 변했을 때만 텍스트를 갱신해 매 프레임 문자열 GC 할당을 방지한다.
    /// </summary>
    public class ARPlacementUIController : MonoBehaviour
    {
        [Header("Controllers")]
        [SerializeField] private ARPlaneVisibilityController planeVisibilityController;
        [SerializeField] private ARObjectPlacer objectPlacer;

        [Header("UI References")]
        [SerializeField] private Button togglePlanesButton;
        [SerializeField] private Text togglePlanesButtonText;
        [SerializeField] private Button clearObjectsButton;
        [SerializeField] private Text statusText;

        private int lastFloorCount = -1;
        private int lastWallCount = -1;
        private int lastPlacedCount = -1;

        private void Start()
        {
            togglePlanesButton.onClick.AddListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.AddListener(OnClickClearObjects);
            UpdateButtonLabel(planeVisibilityController.IsPlaneVisible);
        }

        private void OnDestroy()
        {
            togglePlanesButton.onClick.RemoveListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.RemoveListener(OnClickClearObjects);
        }

        private void Update()
        {
            int floors = planeVisibilityController.FloorCount;
            int walls = planeVisibilityController.WallCount;
            int placed = objectPlacer.PlacedCount;

            // 값이 바뀐 프레임에만 문자열을 새로 만들어 GC 낭비를 막는다.
            if (floors != lastFloorCount || walls != lastWallCount || placed != lastPlacedCount)
            {
                lastFloorCount = floors;
                lastWallCount = walls;
                lastPlacedCount = placed;
                statusText.text = "Floor: " + floors + " | Wall: " + walls + " | Placed: " + placed;
            }
        }

        public void OnClickTogglePlanes()
        {
            bool visible = planeVisibilityController.TogglePlaneVisibility();
            UpdateButtonLabel(visible);
        }

        public void OnClickClearObjects()
        {
            objectPlacer.ClearAllPlacedObjects();
        }

        private void UpdateButtonLabel(bool visible)
        {
            if (visible)
            {
                togglePlanesButtonText.text = "HIDE PLANES";
            }
            else
            {
                togglePlanesButtonText.text = "SHOW PLANES";
            }
        }
    }
}
