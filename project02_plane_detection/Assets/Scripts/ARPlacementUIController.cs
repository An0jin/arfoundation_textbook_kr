using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    /// <summary>
    /// 평면 표시 토글 버튼, 배치 초기화 버튼, 상태 텍스트 UI만 담당한다.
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

        private void Start()
        {
            togglePlanesButton.onClick.AddListener(OnClickTogglePlanes);
            clearObjectsButton.onClick.AddListener(OnClickClearObjects);
            UpdateButtonLabel(planeVisibilityController.IsPlaneVisible);
        }

        private void Update()
        {
            // 현재 인식된 바닥(Floor) 수, 벽면(Wall) 수, 배치된 오브젝트 수를 실시간으로 표시한다.
            statusText.text = "Floor: " + planeVisibilityController.GetFloorCount()
                + " | Wall: " + planeVisibilityController.GetWallCount()
                + " | Placed: " + objectPlacer.PlacedCount;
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
