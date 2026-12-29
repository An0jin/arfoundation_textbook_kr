using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    public class DeleteButton : MonoBehaviour
    {
        [SerializeField] private ARCharacterApp characterApp;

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
            characterApp.DeletePlayer();
        }
    }
}
