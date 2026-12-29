using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    public class DeleteButton : MonoBehaviour
    {
        [SerializeField] private ARPlanePlacementApp placementApp;

        private Button button;

        private void Start()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickDelete);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickDelete);
        }

        public void OnClickDelete()
        {
            placementApp.ClearObjects();
        }
    }
}
