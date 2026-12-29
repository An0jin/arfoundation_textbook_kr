using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    public class StatusUI : MonoBehaviour
    {
        [SerializeField] private PlaneController planeController;
        [SerializeField] private ObjectPlacer objectPlacer;
        [SerializeField] private Text statusText;

        private int floorCount;
        private int wallCount;
        private int placedCount;

        private void OnEnable()
        {
            planeController.OnPlaneCountChanged += HandlePlaneCountChanged;
            objectPlacer.OnPlacedCountChanged += HandlePlacedCountChanged;
            RefreshText();
        }

        private void OnDisable()
        {
            planeController.OnPlaneCountChanged -= HandlePlaneCountChanged;
            objectPlacer.OnPlacedCountChanged -= HandlePlacedCountChanged;
        }

        private void HandlePlaneCountChanged(int floor, int wall)
        {
            floorCount = floor;
            wallCount = wall;
            RefreshText();
        }

        private void HandlePlacedCountChanged(int placed)
        {
            placedCount = placed;
            RefreshText();
        }

        private void RefreshText()
        {
            statusText.text = "Floor: " + floorCount + " | Wall: " + wallCount + " | Placed: " + placedCount;
        }
    }
}
